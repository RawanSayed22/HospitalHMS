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
    /// Represents a patient in the hospital system with admission, discharge, and stay duration details.
    /// </summary>
    public class Patient : Person
    {
        /// <summary>
        /// The disease or condition of the patient.
        /// </summary>
        public string Disease { get; set; }

        /// <summary>
        /// The date when the patient was admitted.
        /// </summary>
        public DateTime AdmissionDate { get; private set; }

        /// <summary>
        /// The date when the patient was discharged.
        /// </summary>
        public DateTime DischargeDate { get; private set; }

        /// <summary>
        /// Indicates whether the patient is currently admitted.
        /// </summary>
        public bool IsAdmitted { get; private set; }

        /// <summary>
        /// The room number assigned to the patient (nullable if not admitted).
        /// </summary>
        public int? RoomNumber { get; private set; }

        /// <summary>
        /// Initializes a new instance of the Patient class.
        /// </summary>
        public Patient(string id, string name, int age, Gender gender, string disease)
            : base(id, name, age, gender)
        {
            Disease = disease;
            IsAdmitted = false;
        }

        /// <summary>
        /// Admits the patient to the hospital with the given date and room number.
        /// </summary>
        public void Admit(DateTime date, int roomNumber)
        {
            AdmissionDate = date;
            RoomNumber = roomNumber;
            IsAdmitted = true;
        }

        /// <summary>
        /// Discharges the patient from the hospital and records the discharge date.
        /// </summary>
        public void Discharge(DateTime date)
        {
            DischargeDate = date;
            IsAdmitted = false;
        }

        /// <summary>
        /// Calculates the total stay duration in days between admission and discharge.
        /// </summary>
        public int CalculateStayDuration()
        {
            if (AdmissionDate == default || DischargeDate == default)
                return 0;

            return (DischargeDate - AdmissionDate).Days;
        }

        /// <summary>
        /// Displays the patient's information in a single line.
        /// </summary>
        public override void DisplayInfo()
        {
            Console.WriteLine($"[Patient] ID: {Id}, Name: {Name}, Age: {Age}, Gender: {Gender}, " +
                              $"Disease: {Disease}, Admitted: {IsAdmitted}, Room: {RoomNumber}");
        }

        /// <summary>
        /// Creates a deep copy of the current Patient object.
        /// </summary>
        public Patient DeepClone()
        {
            return new Patient(Id, Name, Age, Gender, Disease)
            {
                AdmissionDate = this.AdmissionDate,
                DischargeDate = this.DischargeDate,
                IsAdmitted = this.IsAdmitted,
                RoomNumber = this.RoomNumber
            };
        }

        /// <summary>
        /// Inner class used to compare patients based on their stay duration.
        /// </summary>
        public class StayDurationComparer : IComparer<Patient>
        {
            /// <summary>
            /// Compares two patients by their stay duration in days.
            /// </summary>
            public int Compare(Patient x, Patient y)
            {
                if (x == null || y == null) return 0;
                return x.CalculateStayDuration().CompareTo(y.CalculateStayDuration());
            }
        }

        /// <summary>
        /// Allows explicit casting of a Patient object to int (returns stay duration in days).
        /// </summary>
        public static explicit operator int(Patient p)
        {
            return p.CalculateStayDuration();
        }

        /// <summary>
        /// Overrides the GetRole method to return "Patient".
        /// </summary>
        public override string GetRole()
        {
            return "Patient";
        }
    }
}

