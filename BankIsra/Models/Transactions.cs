using BankIsra.DB;
using System;
using System.Data;

namespace BankIsra.Models
{
    /// <summary>
    /// Represents a money transaction between two accounts.
    /// </summary>
    public class Transactions : BaseEntity
    {
        private readonly TransactionsDB db = TransactionsDB.GetInstance();

        /// <summary>
        /// Unique ID of the transaction.
        /// </summary>
        public int TransactionID { get; set; }

        /// <summary>
        /// The account from which the money is sent.
        /// </summary>
        public string FromAccountID { get; set; }

        /// <summary>
        /// The account to which the money is transferred.
        /// </summary>
        public string ToAccountID { get; set; }

        /// <summary>
        /// Amount of money transferred.
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// Date and time the transaction occurred.
        /// </summary>
        public DateTime TransactionDate { get; set; }

        public Transactions() { }

        /// <summary>
        /// Constructs a new transaction with specified source, destination, and amount.
        /// </summary>
        public Transactions(string fromAccountID, string toAccountID, double amount)
        {
            this.FromAccountID = fromAccountID;
            this.ToAccountID = toAccountID;
            this.Amount = amount;
            this.TransactionDate = DateTime.Now;
        }

        /// <summary>
        /// Constructs a transaction from a database row.
        /// </summary>
        public Transactions(DataRow dataRow)
        {
            this.DataRow = dataRow;
            this.TransactionID = int.Parse(dataRow["TransactionID"].ToString());
            this.FromAccountID = dataRow["FromAccountID"].ToString();
            this.ToAccountID = dataRow["ToAccountID"].ToString();
            this.Amount = double.Parse(dataRow["Amount"].ToString());
            this.TransactionDate = DateTime.Parse(dataRow["TransactionDate"].ToString());
        }

        /// <summary>
        /// Saves the transaction to the database.
        /// </summary>
        public void Save2DB()
        {
            try
            {
                // FIX: TransactionID was never set (always 0), so the 2nd transaction failed with a duplicate key.
                this.TransactionID = db.GetNextID("TransactionID");

                this.DataRow = db.GetTable().NewRow();
                this.DataRow["TransactionID"] = this.TransactionID;
                this.DataRow["FromAccountID"] = this.FromAccountID;
                this.DataRow["ToAccountID"] = this.ToAccountID;
                this.DataRow["Amount"] = this.Amount;
                this.DataRow["TransactionDate"] = this.TransactionDate;

                db.AddRow(this.DataRow);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to save the transaction to the database: " + ex.Message, ex);
            }
        }
    }
}
