using HospitalHMS.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HospitalHMS.Models
{
    /// <summary>
    /// Represents a nurse working in a hospital department.
    /// </summary>
    public class Nurse : Person, IStaff
    {
        /// <summary>
        /// The total number of hours the nurse has worked in a month.
        /// </summary>
        public int ShiftHours { get; set; }

        /// <summary>
        /// Initializes a new instance of the Nurse class.
        /// </summary>
        public Nurse(string id, string name, int age, Gender gender, int shiftHours)
            : base(id, name, age, gender)
        {
            ShiftHours = shiftHours;
        }

        /// <summary>
        /// Performs the nurse's duty by assisting patients.
        /// </summary>
        public void PerformDuty()
        {
            Console.WriteLine($"Nurse {Name} is assisting patients.");
        }

        /// <summary>
        /// Calculates the monthly bonus based on working hours.
        /// </summary>
        public decimal CalculateMonthlyBonus()
        {
            return ShiftHours > 160 ? 1000 : 500;
        }

        /// <summary>
        /// Returns the role of the person as "Nurse".
        /// </summary>
        public new string GetRole()
        {
            return "Nurse";
        }

        /// <summary>
        /// Displays the nurse's information in a single line.
        /// </summary>
        public override void DisplayInfo()
        {
            Console.WriteLine($"[Nurse] ID: {Id}, Name: {Name}, Age: {Age}, Gender: {Gender}, Shift Hours: {ShiftHours}");
        }
    }
}

