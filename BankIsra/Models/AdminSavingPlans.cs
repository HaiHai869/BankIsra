using BankIsra.DB;
using System;
using System.Collections.Generic;
using System.Data;

namespace BankIsra.Models
{
    /// <summary>
    /// Represents an administrative saving plan with a defined period and profit rate.
    /// </summary>
    public class AdminSavingPlans : BaseEntity
    {
        private readonly AdminSavingPlansDB db = AdminSavingPlansDB.GetInstance();

        /// <summary>
        /// The unique ID of the saving plan.
        /// </summary>
        public int PlanID { get; set; }

        /// <summary>
        /// The duration of the plan.
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// The profit rate of the saving plan.
        /// </summary>
        public double Profit { get; set; }

        /// <summary>
        /// Default constructor.
        /// </summary>
        public AdminSavingPlans() { }

        /// <summary>
        /// Constructs an AdminSavingPlans object from a DataRow.
        /// </summary>
        /// <param name="dataRow">The DataRow containing the plan's data.</param>
        public AdminSavingPlans(DataRow dataRow)
        {
            this.DataRow = dataRow;
            this.PlanID = int.Parse(dataRow["PlanID"].ToString());
            this.Time = DateTime.Parse(dataRow["Time1"].ToString());
            this.Profit = double.Parse(dataRow["Profits1"].ToString());
        }

        /// <summary>
        /// Saves the current plan to the database.
        /// </summary>
        /// <exception cref="Exception">Throws if saving fails.</exception>
        public void Save2DB()
        {
            try
            {
                // FIX: the admin screen never sets PlanID (it was always 0) - take the next free number.
                this.PlanID = db.GetNextID("PlanID");

                this.DataRow = db.GetTable().NewRow();
                this.DataRow["PlanID"] = this.PlanID;
                this.DataRow["Time1"] = this.Time;
                this.DataRow["Profits1"] = this.Profit;
                db.AddRow(this.DataRow);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save AdminSavingPlan to DB: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Updates the current plan in the database.
        /// </summary>
        public void UpdatePlanInDB()
        {
            try
            {
                db.UpdatePlans(this);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update AdminSavingPlan in DB: {ex.Message}", ex);
            }
        }
    }
}
