using BankIsra.DB;
using System;
using System.Collections.Generic;
using System.Data;
using BankIsra.Utilities;

namespace BankIsra.Models
{
    /// <summary>
    /// Represents a customer in the system with personal and authentication details.
    /// </summary>
    public class Customer : BaseEntity
    {
        private readonly CustomerDB db = CustomerDB.GetInstance();

        /// <summary>
        /// Unique identifier for the customer.
        /// </summary>
        public int CustomerID { get; set; }

        /// <summary>
        /// Full name of the customer.
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Email address of the customer.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Hashed password of the customer.
        /// </summary>
        public string Pass { get; set; }

        /// <summary>
        /// Gender of the customer.
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Customer() { }

        /// <summary>
        /// Constructs a customer with given data and hashes the password.
        /// </summary>
        public Customer(int customerID, string fullName, string email, string pass, string gender)
        {
            this.CustomerID = customerID;
            this.FullName = fullName;
            this.Email = email;
            this.Pass = HashUtil.HashPassword(pass);  // Hashing password before storing
            this.Gender = gender;
        }

        /// <summary>
        /// Constructs a customer object from a DataRow.
        /// </summary>
        public Customer(DataRow dataRow)
        {
            this.DataRow = dataRow;
            this.CustomerID = int.Parse(dataRow["CustomerID"].ToString());
            this.FullName = dataRow["FullName"].ToString();
            this.Email = dataRow["Email"].ToString();
            this.Pass = dataRow["UserPass"].ToString();
            this.Gender = dataRow["Gender"].ToString();
        }

        /// <summary>
        /// Saves the customer object to the database.
        /// </summary>
        /// <exception cref="Exception">Throws an exception if saving fails.</exception>
        public void Save2DB()
        {
            try
            {
                this.DataRow = db.GetTable().NewRow();
                this.DataRow["CustomerID"] = this.CustomerID;
                this.DataRow["FullName"] = this.FullName;
                this.DataRow["Email"] = this.Email;
                this.DataRow["UserPass"] = this.Pass;
                this.DataRow["Gender"] = this.Gender;
                db.AddRow(this.DataRow);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to save customer to the database: " + ex.Message, ex);
            }
        }
    }
}
