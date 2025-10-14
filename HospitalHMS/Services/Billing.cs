using HospitalHMS.Interfaces;
using HospitalHMS.Models;
using HospitalHMS.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace HospitalHMS.Services
{
    /// <summary>
    /// Handles patient billing: adding items, calculating totals, and printing invoices.
    /// </summary>
    public class Billing : IBillable
    {
        /// <summary>
        /// Unique identifier for this bill.
        /// </summary>
        public string BillId { get; private set; }

        /// <summary>
        /// ID of the patient this bill belongs to.
        /// </summary>
        public string PatientId { get; private set; }

        /// <summary>
        /// List of items (type, description, amount) in the bill.
        /// </summary>
        private List<(BillItemType Type, string Description, decimal Amount)> Items;

        /// <summary>
        /// Creates a new billing record for a patient object.
        /// </summary>
        public Billing(Patient patient)
        {
            if (patient == null)
                throw new ArgumentNullException(nameof(patient), "Patient cannot be null.");

            PatientId = patient.Id;
            BillId = Utility.GenerateId("BILL");
            Items = new List<(BillItemType, string, decimal)>();
        }

        /// <summary>
        /// Creates a new billing record for a given patient ID.
        /// </summary>
        public Billing(string patientId)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("Patient ID cannot be empty.");

            PatientId = patientId;
            BillId = Utility.GenerateId("BILL");
            Items = new List<(BillItemType, string, decimal)>();
        }

        /// <summary>
        /// Adds a new item to the bill (service, medicine, etc.).
        /// </summary>
        public void AddItem(BillItemType type, string description, decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.");

            Items.Add((type, description, amount));

            // Record action in log file
           Utility.RecordAction($"Added {type}: {description} - {amount:C} to Bill {BillId}");
        }

        /// <summary>
        /// Calculates the total amount of this bill.
        /// </summary>
        public decimal CalculateBill()
        {
            decimal total = 0;
            foreach (var item in Items)
                total += item.Amount;

            return total;
        }

        /// <summary>
        /// Prints the full invoice details on console.
        /// </summary>
        public void PrintInvoice()
        {
            Console.WriteLine($"\n🧾 Invoice ID: {BillId}");
            Console.WriteLine($"Patient ID: {PatientId}");
            Console.WriteLine(new string('-', 45));

            foreach (var item in Items)
            {
                Console.WriteLine($"{item.Type,-15} | {item.Description,-20} | {item.Amount,8:C}");
            }

            Console.WriteLine(new string('-', 45));
            Console.WriteLine($"TOTAL: {CalculateBill():C}");
        }

        /// <summary>
        /// Implicitly converts a Billing object to its total amount.
        /// </summary>
        public static implicit operator decimal(Billing b)
        {
            return b.CalculateBill();
        }
    }
}