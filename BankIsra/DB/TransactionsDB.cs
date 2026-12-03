using BankIsra.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BankIsra.DB
{
    /// <summary>
    /// Handles access to the "Transactions" table.
    /// Supports retrieving and deleting transaction records.
    /// </summary>
    public class TransactionsDB : BaseDB
    {
        private static TransactionsDB instance;

        /// <summary>
        /// Initializes the TransactionsDB and binds it to the "Transactions" table.
        /// </summary>
        public TransactionsDB() : base("Transactions")
        {
        }

        /// <summary>
        /// Returns a singleton instance of TransactionsDB.
        /// </summary>
        public static TransactionsDB GetInstance()
        {
            if (instance == null)
                instance = new TransactionsDB();
            return instance;
        }

        /// <summary>
        /// Retrieves all transactions from the table.
        /// </summary>
        public List<Transactions> GetTransactionsList()
        {
            List<Transactions> list = new List<Transactions>(); // fresh list on every call
            foreach (DataRow dr in table.Rows)
            {
                list.Add(new Transactions(dr));
            }
            return list;
        }

        /// <summary>
        /// Retrieves a specific transaction by its ID.
        /// </summary>
        public Transactions GetTransactionsByID(int ID)
        {
            return this.GetTransactionsList().Find(trs => trs.TransactionID == ID);
        }

        /// <summary>
        /// Deletes a transaction from the table by its ID.
        /// </summary>
        public void DeleteRowByID(int ID)
        {
            try
            {
                Transactions trs = this.GetTransactionsByID(ID);
                if (trs != null)
                {
                    base.DeleteRow(this.table.Select($"TransactionID='{ID}'")[0]);
                }
                else
                {
                    throw new Exception($"Transaction with ID '{ID}' does not exist.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete transaction with ID '{ID}': {ex.Message}", ex);
            }
        }
    }
}
