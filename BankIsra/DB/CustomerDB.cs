using BankIsra.Models;                     
using System;                                
using System.Collections.Generic;            
using System.Data;                          
using System.Linq;                          

namespace BankIsra.DB                       
{
  
    public class CustomerDB : BaseDB        
    {
        private static CustomerDB instance;                      // Singleton instance of CustomerDB.

        /// <summary>
        /// Initializes the CustomerDB and binds it to the "Customers" table.
        /// </summary>
        public CustomerDB() : base("Customers")  // Constructor that passes the table name "Customers" to the base class.
        {
        }

        /// <summary>
        /// Returns the singleton instance of the CustomerDB class.
        /// </summary>
        public static CustomerDB GetInstance()   // Singleton pattern method to get a single instance of the class.
        {
            if (instance == null)                // Check if the instance is null.
                instance = new CustomerDB();     // Create a new instance if it doesn't exist.
            return instance;                     // Return the instance.
        }

        /// <summary>
        /// Retrieves all customers from the table as a list.
        /// </summary>
        public List<Customer> GetCustomersList()         // Retrieves the customers from the table and returns them as a list.
        {
            List<Customer> list = new List<Customer>(); // fresh list on every call
            foreach (DataRow dr in table.Rows)           // Loop through each row in the DataTable.
            {
                list.Add(new Customer(dr));              // Create a Customer object from the DataRow and add it to the list.
            }
            return list;                                 // Return the populated list.
        }

        /// <summary>
        /// Finds and returns a customer by their CustomerID.
        /// </summary>
        public Customer GetCustomerByID(int ID)          // Finds a customer based on their ID.
        {
            return this.GetCustomersList().Find(         // Calls GetCustomersList and uses Find to locate the customer.
                cus => cus.CustomerID == ID);            // Predicate to match the CustomerID.
        }

        /// <summary>
        /// Retrieves all accounts associated with the specified customer ID.
        /// </summary>
        public List<Accounts> GetAccountIDsByCustomerID(int customerID)  // Returns all accounts tied to the customer ID.
        {
            AccountDB n = AccountDB.GetInstance();                       // Get the singleton instance of AccountDB.
            List<Accounts> nm = n.GetAccountsByCustomerID(customerID)   // Retrieve the accounts related to the customer.
                                  .ToList();                             // Convert the result to a List<Accounts>.
            return nm;                                                   // Return the list of accounts.
        }

        /// <summary>
        /// Deletes a customer row based on the given ID.
        /// </summary>
        public void DeleteRowByID(int ID)            // Deletes a customer from the table by ID.
        {
            try
            {
                Customer cus = this.GetCustomerByID(ID);     // Get the customer by ID.
                if (cus != null)                             // If the customer exists...
                {
                    base.DeleteRow(                          // Call the base class method to delete the row.
                        this.table.Select(                   // Use DataTable.Select to find the row with matching ID.
                            $"CustomerID='{ID}'")[0]);       // Retrieve the first match (there should be only one).
                }
                else
                {
                    throw new Exception(                     // Throw exception if the customer was not found.
                        $"Customer with ID '{ID}' does not exist.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(                         // Wrap the exception in a new message for more context.
                    $"Failed to delete customer with ID '{ID}': {ex.Message}", ex);
            }
        }
    }
}
