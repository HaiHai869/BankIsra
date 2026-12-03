using BankIsra.DB;
using System;
using System.Data;

namespace BankIsra.Models
{
    /// <summary>
    /// Represents a loan taken by a customer to a specific account.
    /// </summary>
    public class Loan : BaseEntity
    {
        private readonly LoansDB db = LoansDB.GetInstance();

        /// <summary>
        /// Unique identifier for the loan operation.
        /// </summary>
        public int operationID { get; set; }

        /// <summary>
        /// The amount of money loaned.
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// The account ID to which the loan was given.
        /// </summary>
        public string ToAccount { get; set; }

        /// <summary>
        /// The date the loan was issued.
        /// </summary>
        public DateTime DateOperation { get; set; }

        /// <summary>
        /// The date the loan is expected to be returned.
        /// </summary>
        public DateTime ReturnDate { get; set; }

        /// <summary>
        /// The total amount to be returned (loan + interest).
        /// </summary>
        public double ReturnAmount { get; set; }

        public Loan() { }

        /// <summary>
        /// Initializes a new loan with specified details.
        /// </summary>
        public Loan(int operationID, double amount, string toAccount)
        {
            this.operationID = operationID;
            this.Amount = amount;
            this.ToAccount = toAccount;
            this.DateOperation = DateTime.Now;
            this.ReturnDate = DateTime.Now.AddDays(30);
            this.ReturnAmount = amount ; 
        }

        /// <summary>
        /// Initializes a loan instance from a DataRow.
        /// </summary>
        public Loan(DataRow dataRow)
        {
            this.DataRow = dataRow;
            this.operationID = int.Parse(dataRow["operationID"].ToString());
            this.Amount = double.Parse(dataRow["Amount"].ToString());
            this.ToAccount = dataRow["ToAccount"].ToString();
            this.DateOperation = DateTime.Parse(dataRow["DateOperation"].ToString());
            this.ReturnDate = DateTime.Parse(dataRow["ReturnDate"].ToString());
            this.ReturnAmount = double.Parse(dataRow["ReturnAmount"].ToString());
        }

        /// <summary>
        /// Saves this loan to the database.
        /// </summary>
        /// <exception cref="Exception">Thrown if saving fails.</exception>
        public void Save2DB()
        {
            try
            {
                this.DataRow = db.GetTable().NewRow();
                this.DataRow["operationID"] = this.operationID;
                this.DataRow["Amount"] = this.Amount;
                this.DataRow["ToAccount"] = this.ToAccount;
                this.DataRow["DateOperation"] = this.DateOperation;
                this.DataRow["ReturnDate"] = this.ReturnDate;
                this.DataRow["ReturnAmount"] = this.ReturnAmount;

                db.AddRow(this.DataRow);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to save loan to database: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Updates the loan record in the database with current values.
        /// </summary>
        public void UpdateLoanInDB()
        {
            db.UpdateLoan(this);
        }
    }
}
