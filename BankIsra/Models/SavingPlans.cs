using BankIsra.DB;
using System;
using System.Data;

namespace BankIsra.Models
{
    /// <summary>
    /// Represents a customer's saving plan linked to a predefined admin plan.
    /// </summary>
    public class SavingPlans : BaseEntity
    {
        private readonly SavingPlansDB db = SavingPlansDB.GetInstance();

        /// <summary>
        /// ID of the saving plan (referencing admin saving plans).
        /// </summary>
        public int PlanID { get; set; }

        /// <summary>
        /// Date when the saving plan matures.
        /// </summary>
        public DateTime ReturnTime { get; set; }

        /// <summary>
        /// Amount of money invested.
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// Final amount the user will receive (including profit).
        /// </summary>
        public double WorthAmount { get; set; }

        /// <summary>
        /// ID of the customer who owns this saving plan.
        /// </summary>
        public int customerID { get; set; }

        /// <summary>
        /// The account to which the saving plan is linked.
        /// </summary>
        public string AccountID { get; set; }

        public SavingPlans() { }

        /// <summary>
        /// Initializes a new saving plan instance based on plan ID and user input.
        /// </summary>
        public SavingPlans(int planID, double amount, int customerID, string accountID)
        {
            AdminSavingPlansDB s = AdminSavingPlansDB.GetInstance();
            AdminSavingPlans adminPlan = s.GetAdminSavingPlansByID(planID);
            if (adminPlan == null)
                throw new Exception($"Saving plan '{planID}' does not exist.");

            this.PlanID = planID;
            this.ReturnTime = adminPlan.Time;
            this.Amount = amount;
            this.customerID = customerID;
            this.WorthAmount = amount * adminPlan.Profit;
            this.AccountID = accountID;
        }

        /// <summary>
        /// Constructs a saving plan instance from a DataRow.
        /// </summary>
        public SavingPlans(DataRow dataRow)
        {
            this.DataRow = dataRow;
            this.PlanID = int.Parse(dataRow["PlanID"].ToString());
            this.ReturnTime = DateTime.Parse(dataRow["RreturnTime"].ToString());
            this.Amount = double.Parse(dataRow["Amount"].ToString());
            this.WorthAmount = double.Parse(dataRow["WorthAmount"].ToString());
            this.customerID = int.Parse(dataRow["CustomerID"].ToString());
            this.AccountID = dataRow["AccountID"].ToString();
        }

        /// <summary>
        /// Saves the saving plan to the database.
        /// </summary>
        public void Save2DB()
        {
            try
            {
                this.DataRow = db.GetTable().NewRow();
                this.DataRow["PlanID"] = this.PlanID;
                this.DataRow["RreturnTime"] = this.ReturnTime;
                this.DataRow["Amount"] = this.Amount;
                this.DataRow["WorthAmount"] = this.WorthAmount;
                this.DataRow["CustomerID"] = this.customerID;
                this.DataRow["AccountID"] = this.AccountID;

                db.AddRow(this.DataRow);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to save the saving plan to the database: " + ex.Message, ex);
            }
        }
    }
}
