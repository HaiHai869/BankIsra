using BankIsra.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BankIsra.DB
{
    /// <summary>
    /// Provides database operations for the "Loans" table.
    /// Supports fetching, updating, and deleting loan records.
    /// </summary>
    public class LoansDB : BaseDB
    {
        private static LoansDB instance;

        /// <summary>
        /// Initializes the LoansDB and binds it to the "Loans" table.
        /// </summary>
        public LoansDB() : base("Loans")
        {
        }

        /// <summary>
        /// Returns the singleton instance of the LoansDB class.
        /// </summary>
        public static LoansDB GetInstance()
        {
            if (instance == null)
                instance = new LoansDB();
            return instance;
        }

        /// <summary>
        /// Retrieves all loan records from the table.
        /// </summary>
        public List<Loan> GetLoansList()
        {
            List<Loan> list = new List<Loan>(); // fresh list on every call
            foreach (DataRow dr in table.Rows)
            {
                list.Add(new Loan(dr));
            }
            return list;
        }

        /// <summary>
        /// Finds and returns a loan by its operation ID.
        /// </summary>
        public Loan GetLoanByID(int ID)
        {
            return this.GetLoansList().Find(ln => ln.operationID == ID);
        }

        /// <summary>
        /// Updates the ReturnAmount of a loan in the database.
        /// </summary>
        public void UpdateLoan(Loan updatedLoan)
        {
            try
            {
                DataRow loanRow = this.table.Select($"operationID = '{updatedLoan.operationID}'").FirstOrDefault();
                if (loanRow == null)
                    throw new Exception($"Loan with operationID '{updatedLoan.operationID}' not found.");

                loanRow["ReturnAmount"] = updatedLoan.ReturnAmount;
                SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update loan with operationID '{updatedLoan.operationID}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Retrieves all loans that are assigned to a specific account ID.
        /// </summary>
        public List<Loan> GetLoansByAccountID(string accountID)
        {
            return this.GetLoansList().Where(loan => loan.ToAccount == accountID).ToList();
        }

        /// <summary>
        /// Deletes a loan record by its operation ID.
        /// </summary>
        public void DeleteRowByID(int ID)
        {
            try
            {
                Loan loan = this.GetLoanByID(ID);
                if (loan != null)
                {
                    base.DeleteRow(this.table.Select($"operationID='{ID}'")[0]);
                }
                else
                {
                    throw new Exception($"Loan with ID '{ID}' does not exist.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete loan with ID '{ID}': {ex.Message}", ex);
            }
        }
    }
}

