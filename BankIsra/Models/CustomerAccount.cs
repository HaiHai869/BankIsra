using BankIsra.DB;
using System;
using System.Data;

namespace BankIsra.Models
{
    /// <summary>
    /// Represents the relationship between a customer and an account.
    /// </summary>
    public class CustomerAccount : BaseEntity
    {
        private readonly CustomerAccountDB db = CustomerAccountDB.GetInstance();

        /// <summary>
        /// The ID of the customer.
        /// </summary>
        public int CustomerID { get; set; }

        /// <summary>
        /// The ID of the account.
        /// </summary>
        public string AccountID { get; set; }

        /// <summary>
        /// Constructs a new CustomerAccount object from an account and customer.
        /// </summary>
        public CustomerAccount(Accounts account, Customer customer)
        {
            this.CustomerID = customer.CustomerID;
            this.AccountID = account.AcountID;
        }

        /// <summary>
        /// Constructs a CustomerAccount object from a DataRow.
        /// </summary>
        public CustomerAccount(DataRow dataRow)
        {
            this.DataRow = dataRow;
            this.CustomerID = int.Parse(dataRow["CustomerID"].ToString());
            this.AccountID = dataRow["AccountID"].ToString();
        }

        /// <summary>
        /// Saves the CustomerAccount object to the database.
        /// </summary>
        /// <exception cref="Exception">Throws if saving fails.</exception>
        public void Save2DB()
        {
            try
            {
                this.DataRow = db.GetTable().NewRow();
                this.DataRow["CustomerID"] = this.CustomerID;
                this.DataRow["AccountID"] = this.AccountID;
                db.AddRow(this.DataRow);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to save customer-account relation to the database: " + ex.Message, ex);
            }
        }
    }
}


