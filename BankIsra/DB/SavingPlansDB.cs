using BankIsra.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BankIsra.DB
{
    /// <summary>
    /// Handles data access for the "SavingPlans" table.
    /// Provides methods to retrieve, search, and delete saving plan records.
    /// </summary>
    public class SavingPlansDB : BaseDB
    {
        private static SavingPlansDB instance;

        /// <summary>
        /// Initializes the SavingPlansDB with the "SavingPlans" table.
        /// </summary>
        public SavingPlansDB() : base("SavingPlans")
        {
        }

        /// <summary>
        /// Returns a singleton instance of the SavingPlansDB class.
        /// </summary>
        public static SavingPlansDB GetInstance()
        {
            if (instance == null)
                instance = new SavingPlansDB();
            return instance;
        }

        /// <summary>
        /// Retrieves all saving plans from the database.
        /// </summary>
        public List<SavingPlans> GetSavingPlansList()
        {
            List<SavingPlans> list = new List<SavingPlans>(); // fresh list on every call
            foreach (DataRow dr in table.Rows)
            {
                list.Add(new SavingPlans(dr));
            }
            return list;
        }

        /// <summary>
        /// Retrieves all saving plans associated with a specific customer ID.
        /// </summary>
        public List<SavingPlans> GetSavingPlansByCustomerID(int ID)
        {
            return this.GetSavingPlansList().Where(sp => sp.customerID == ID).ToList();
        }

        /// <summary>
        /// Finds a specific saving plan by PlanID and AccountID.
        /// </summary>
        public SavingPlans GetSavingPlanByPlanID(int PLanID, string AID)
        {
            return this.GetSavingPlansList().Find(sp => sp.AccountID == AID && sp.PlanID == PLanID);
        }

        /// <summary>
        /// Deletes a saving plan based on PlanID and AccountID.
        /// </summary>
        public void DeleteRowByPlanID(int PID, string ACD)
        {
            try
            {
                SavingPlans sp = this.GetSavingPlanByPlanID(PID, ACD);
                if (sp != null)
                {
                    base.DeleteRow(this.table.Select($"PlanID='{PID}' AND AccountID = '{(ACD ?? "").Replace("'", "''")}'")[0]);
                }
                else
                {
                    throw new Exception($"Saving plan with PlanID='{PID}' and AccountID='{ACD}' not found.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete saving plan with PlanID='{PID}' and AccountID='{ACD}': {ex.Message}", ex);
            }
        }
    }
}
