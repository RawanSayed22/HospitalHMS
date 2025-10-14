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
    /// Represents a doctor in the hospital.
    /// </summary>
    public sealed class Doctor : Person, IComparable<Doctor>
    {
        // Static field to count total doctors created
        public static int Count = 0;

        // Properties
        public string Specialization { get; set; }
        public decimal Salary { get; set; }

        /// <summary>
        /// Creates a new Doctor with full details.
        /// </summary>
        public Doctor(string id, string name, int age, Gender gender, string specialization, decimal salary)
            : base(id, name, age, gender)
        {
            if (salary <= 0)
                throw new ArgumentException("Salary must be greater than 0.");

            Specialization = specialization;
            Salary = salary;
            Count++; 
        }

        /// <summary>
        /// Displays doctor information in one line.
        /// </summary>
        public override void DisplayInfo()
        {
            Console.WriteLine($"ID: {Id}, Name: {Name}, Age: {Age}, Gender: {Gender}, " +
                              $"Specialization: {Specialization}, Salary: {Salary:C}, Role: {GetRole()}");
        }

        /// <summary>
        /// Returns the role of this person as Doctor.
        /// </summary>
        public override string GetRole()
        {
            return "Doctor";
        }

        /// <summary>
        /// Compares doctors by their salary (ascending order).
        /// </summary>
        public int CompareTo(Doctor other)
        {
            if (other == null) return 1;
            return this.Salary.CompareTo(other.Salary);
        }

        /// <summary>
        /// Equality operator compares doctors by Id.
        /// </summary>
        public static bool operator ==(Doctor a, Doctor b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Id == b.Id;
        }

        /// <summary>
        /// Inequality operator compares doctors by Id.
        /// </summary>
        public static bool operator !=(Doctor a, Doctor b)
        {
            return !(a == b);
        }

        /// <summary>
        /// Overrides Equals to match the == operator behavior.
        /// </summary>
        public override bool Equals(object obj)
        {
            return obj is Doctor doctor && this.Id == doctor.Id;
        }

        /// <summary>
        /// Overrides GetHashCode to be consistent with Equals.
        /// </summary>
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}

