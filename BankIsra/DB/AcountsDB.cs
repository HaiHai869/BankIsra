using BankIsra.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BankIsra.DB
{
    public class AccountDB : BaseDB
    {
        private static AccountDB instance;

        public AccountDB() : base("Accounts") { }

        public static AccountDB GetInstance()
        {
            if (instance == null)
                instance = new AccountDB();
            return instance;
        }

        /// <summary>
        /// Returns the full list of accounts by creating Account objects from DataTable rows
        /// </summary>
        public List<Accounts> GetAccountsList()
        {
            List<Accounts> list = new List<Accounts>(); // fresh list on every call
            foreach (DataRow dr in table.Rows)
            {
                list.Add(new Accounts(dr));
            }
            return list;
        }

        /// <summary>
        /// Returns an account object by its ID
        /// </summary>
        public Accounts GetAccountsByID(string ID)
        {
            return this.GetAccountsList().Find(acc => acc.AcountID == ID);
        }

        /// <summary>
        /// Returns the customer associated with a given account ID
        /// </summary>
        public Customer GetCustomerByAccountID(string accountID)
        {
            try
            {
                CustomerAccountDB caDB = CustomerAccountDB.GetInstance();
                List<CustomerAccount> customerAccounts = caDB.GetCustomerAccountList()
                    .Where(a => a.AccountID == accountID)
                    .ToList();

                var match = customerAccounts.Find(e => e.AccountID == accountID);
                if (match == null)
                    throw new Exception($"No customer-account relationship found for Account ID '{accountID}'.");

                CustomerDB cb = CustomerDB.GetInstance();
                Customer customer = cb.GetCustomerByID(match.CustomerID);
                return customer;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving customer for Account ID '{accountID}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Returns all accounts associated with a given customer ID
        /// </summary>
        public List<Accounts> GetAccountsByCustomerID(int customerID)
        {
            List<Accounts> accounts = new List<Accounts>();
            try
            {
                CustomerAccountDB caDB = CustomerAccountDB.GetInstance();
                var customerAccounts = caDB.GetCustomerAccountList()
                    .Where(ca => ca.CustomerID == customerID)
                    .ToList();

                foreach (var customerAccount in customerAccounts)
                {
                    var account = this.GetAccountsByID(customerAccount.AccountID);
                    if (account != null)
                    {
                        accounts.Add(account);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving accounts for Customer ID {customerID}: {ex.Message}", ex);
            }

            return accounts;
        }

        /// <summary>
        /// Updates the balance of an account and saves the change
        /// </summary>
        public void UpdateAccount(Accounts updatedAccount)
        {
            try
            {
                DataRow accountRow = FindRow(updatedAccount.AcountID);
                if (accountRow == null)
                    throw new Exception($"Account with ID '{updatedAccount.AcountID}' not found.");

                accountRow["Balance"] = updatedAccount.Balance;
                SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating account '{updatedAccount.AcountID}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Finds the DataRow of an account (null if it does not exist).
        /// </summary>
        private DataRow FindRow(string accountID)
        {
            string safeID = (accountID ?? "").Replace("'", "''");
            return this.table.Select($"AccountID = '{safeID}'").FirstOrDefault();
        }

        /// <summary>
        /// Adds (or subtracts, when delta is negative) money from the balance that is stored in the table RIGHT NOW,
        /// and saves it. Using the stored balance (and not an old copy held by a window) prevents lost updates.
        /// Returns the new balance. Throws if the balance would become negative (unless allowNegative is true).
        /// </summary>
        public double AdjustBalance(string accountID, double delta, bool allowNegative = false)
        {
            DataRow row = FindRow(accountID);
            if (row == null)
                throw new Exception($"Account with ID '{accountID}' not found.");

            double current = row["Balance"] == DBNull.Value ? 0 : Convert.ToDouble(row["Balance"]);
            double updated = Math.Round(current + delta, 2);

            if (!allowNegative && updated < 0)
                throw new InvalidOperationException("Insufficient funds.");

            row["Balance"] = updated;
            SaveChanges();
            return updated;
        }

        /// <summary>
        /// Checks if an account ID already exists in the database
        /// </summary>
        public bool AccountIDExists(string accountID)
        {
            return this.GetAccountsList().Any(acc => acc.AcountID == accountID);
        }

        /// <summary>
        /// Deletes an account row from the table by ID
        /// </summary>
        public void DeleteRowByID(string ID)
        {
            try
            {
                Accounts acc = this.GetAccountsByID(ID);
                if (acc != null)
                {
                    base.DeleteRow(FindRow(ID));
                }
                else
                {
                    throw new Exception($"Account with ID '{ID}' not found.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting account with ID '{ID}': {ex.Message}", ex);
            }
        }
    }
}
