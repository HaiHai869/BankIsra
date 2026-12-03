using BankIsra.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BankIsra.DB
{
    /// <summary>
    /// Handles database operations for the CustomerAccount table.
    /// Provides methods to retrieve, delete, and access customer-account relationships.
    /// </summary>
    public class CustomerAccountDB : BaseDB
    {
        private static CustomerAccountDB instance;

        /// <summary>
        /// Initializes the CustomerAccountDB with the "CustomerAccounts" table.
        /// </summary>
        public CustomerAccountDB() : base("CustomerAccounts")
        {
        }

        /// <summary>
        /// Returns a singleton instance of CustomerAccountDB.
        /// </summary>
        public static CustomerAccountDB GetInstance()
        {
            if (instance == null)
                instance = new CustomerAccountDB();
            return instance;
        }

        /// <summary>
        /// Retrieves all customer-account records as a list.
        /// </summary>
        public List<CustomerAccount> GetCustomerAccountList()
        {
            List<CustomerAccount> list = new List<CustomerAccount>(); // fresh list on every call
            foreach (DataRow dr in table.Rows)
            {
                list.Add(new CustomerAccount(dr));
            }
            return list;
        }

        /// <summary>
        /// Retrieves a CustomerAccount object by account ID.
        /// </summary>
        public CustomerAccount GetCustomerAccountByAccountID(string ID)
        {
            return this.GetCustomerAccountList().Find(ca => ca.AccountID == ID);
        }

        /// <summary>
        /// Retrieves a CustomerAccount object by customer ID.
        /// </summary>
        public CustomerAccount GetCustomerAccountByID(int ID)
        {
            return this.GetCustomerAccountList().Find(ca => ca.CustomerID == ID);
        }

        /// <summary>
        /// Deletes all rows in the table that match the given account ID.
        /// </summary>
        public void DeleteRowByAccountID(string accountID)
        {
            try
            {
                DataRow[] rows = this.table.Select($"AccountID = '{accountID}'");
                foreach (DataRow row in rows)
                {
                    base.DeleteRow(row);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete rows by AccountID '{accountID}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Deletes all rows in the table that match the given customer ID.
        /// </summary>
        public void DeleteAllRowsByCustomerID(int customerID)
        {
            try
            {
                DataRow[] rows = this.table.Select($"CustomerID = {customerID}");
                foreach (DataRow row in rows)
                {
                    base.DeleteRow(row);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete rows by CustomerID '{customerID}': {ex.Message}", ex);
            }
        }
    }
}
