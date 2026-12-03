using BankIsra.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BankIsra.DB
{
    /// <summary>
    /// Handles access to AdminSavingPlans table and provides operations to retrieve, update, and delete plan data.
    /// </summary>
    public class AdminSavingPlansDB : BaseDB
    {
        private static AdminSavingPlansDB instance;

        /// <summary>
        /// Initializes the AdminSavingPlansDB with table name "AdminSavingPlans"
        /// </summary>
        public AdminSavingPlansDB() : base("AdminSavingPlans")
        {
        }

        /// <summary>
        /// Returns the singleton instance of AdminSavingPlansDB
        /// </summary>
        public static AdminSavingPlansDB GetInstance()
        {
            if (instance == null)
                instance = new AdminSavingPlansDB();
            return instance;
        }

        /// <summary>
        /// Retrieves all admin saving plans from the table.
        /// </summary>
        public List<AdminSavingPlans> GetAdminSavingPlansList()
        {
            List<AdminSavingPlans> list = new List<AdminSavingPlans>(); // fresh list on every call
            foreach (DataRow dr in table.Rows)
            {
                list.Add(new AdminSavingPlans(dr));
            }
            return list;
        }

        /// <summary>
        /// Retrieves a specific admin saving plan by its ID.
        /// </summary>
        public AdminSavingPlans GetAdminSavingPlansByID(int ID)
        {
            return this.GetAdminSavingPlansList().Find(asp => asp.PlanID == ID);
        }

        /// <summary>
        /// Deletes a saving plan from the table using its ID.
        /// </summary>
        public void DeleteRowByID(int ID)
        {
            try
            {
                AdminSavingPlans asp = this.GetAdminSavingPlansByID(ID);
                if (asp != null)
                {
                    base.DeleteRow(this.table.Select($"PlanID='{ID}'")[0]);
                }
                else
                {
                    throw new Exception($"Plan with ID '{ID}' does not exist.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete saving plan with ID '{ID}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Updates the Time1 field of a specific saving plan.
        /// </summary>
        public void UpdatePlans(AdminSavingPlans sp)
        {
            try
            {
                DataRow planRow = this.table.Select($"PlanID = '{sp.PlanID}'").FirstOrDefault();
                if (planRow == null)
                    throw new Exception($"Plan with ID '{sp.PlanID}' not found.");

                planRow["Time1"] = sp.Time;
                SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update plan with ID '{sp.PlanID}': {ex.Message}", ex);
            }
        }
    }
}
