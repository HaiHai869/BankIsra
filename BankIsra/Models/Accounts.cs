using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using BankIsra.DB;

namespace BankIsra.Models
{
    /// <summary>
    /// Represents an account with an ID and balance.
    /// </summary>
    public class Accounts : BaseEntity
    {
        private readonly AccountDB db = AccountDB.GetInstance();

        /// <summary>
        /// Account ID.
        /// </summary>
        public string AcountID { get; set; }

        /// <summary>
        /// Account balance.
        /// </summary>
        public double Balance { get; set; }

        /// <summary>
        /// Default constructor. Initializes account with a unique ID and balance set to 0.
        /// </summary>
        public Accounts()
        {
            this.AcountID = GenerateUniqueID();
            this.Balance = 0;
        }

        /// <summary>
        /// Constructor that creates an account from a DataRow.
        /// </summary>
        public Accounts(DataRow dataRow)
        {
            this.DataRow = dataRow;
            this.AcountID = dataRow["AccountID"].ToString();
            this.Balance = double.Parse(dataRow["Balance"].ToString());
        }

        /// <summary>
        /// Saves the account to the database.
        /// </summary>
        public void Save2DB()
        {
            try
            {
                // Check if the account already exists
                if (db.AccountIDExists(this.AcountID))
                {
                    throw new Exception($"An account with ID '{this.AcountID}' already exists.");
                }

                // Create a new row and populate it
                this.DataRow = db.GetTable().NewRow();
                this.DataRow["AccountID"] = this.AcountID;
                this.DataRow["Balance"] = this.Balance;

                // Add row to DB
                db.AddRow(this.DataRow);
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                throw new Exception($"Error while saving the account: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Updates the account in the database.
        /// </summary>
        public void UpdateAccountInDB()
        {
            try
            {
                db.UpdateAccount(this);
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                throw new Exception($"Error while updating the account: {ex.Message}", ex);
            }
        }

        private static Random random = new Random();

        public static string GenerateUniqueID(int letterCountMin = 2, int letterCountMax = 4, int length = 6) 
        {
            try
            {
                const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                const string digits = "0123456789";

                long totalPossible = 0;

                // Calculate the total number of possible unique IDs
                for (int letterCount = letterCountMin; letterCount <= letterCountMax; letterCount++)
                {
                    int digitCount = length - letterCount;
                    totalPossible += (long)(Math.Pow(letters.Length, letterCount) * Math.Pow(digits.Length, digitCount));
                }

                // Get the current count of existing accounts
                long existingCount = AccountDB.GetInstance().GetAccountsList().Count;

                if (existingCount >= totalPossible)
                {
                    throw new Exception("No available unique IDs. The system has reached its maximum capacity.");
                }

                const int maxAttempts = 10000;
                int attemptCount = 0;

                // Try generating a unique ID with a maximum number of attempts
                while (attemptCount < maxAttempts)
                {
                    // Randomly decide how many letters and digits will be in the ID
                    int letterCount = random.Next(letterCountMin, letterCountMax + 1);
                    int digitCount = length - letterCount;
                    var id = new char[length];

                    // Generate letters and digits for the ID
                    for (int i = 0; i < letterCount; i++)
                    {
                        id[i] = letters[random.Next(letters.Length)];
                    }

                    for (int i = letterCount; i < length; i++)
                    {
                        id[i] = digits[random.Next(digits.Length)];
                    }

                    // Create a new ID by shuffling the characters
                    string newID = new string(id.OrderBy(x => random.Next()).ToArray());

                    // Check if the ID already exists
                    if (!AccountDB.GetInstance().AccountIDExists(newID))
                    {
                        return newID;
                    }

                    attemptCount++;
                }

                // If no unique ID is found after multiple attempts, throw an exception
                throw new Exception("No available unique IDs after multiple attempts.");
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                throw new Exception($"Error generating unique ID: {ex.Message}", ex);
            }
        }
    }
}
