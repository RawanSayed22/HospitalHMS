using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalHMS.Models
{
    using System;
    using System.Collections.Generic;

    namespace HospitalHMS.Models
    {
        /// <summary>
        /// Represents a department in the hospital that contains doctors and nurses.
        /// </summary>
        public class Department
        {
            public string DepartmentName { get; private set; }
            public Doctor HeadDoctor { get; private set; }
            public List<Doctor> Doctors { get; private set; }
            public List<Nurse> Nurses { get; private set; }

            /// <summary>
            /// Initializes a new department with a name and a head doctor.
            /// </summary>
            public Department(string departmentName, Doctor headDoctor)
            {
                if (headDoctor == null)
                    throw new ArgumentNullException(nameof(headDoctor), "Head doctor cannot be null.");

                DepartmentName = departmentName;
                HeadDoctor = headDoctor;
                Doctors = new List<Doctor>();  
                Nurses = new List<Nurse>();    
            }

            /// <summary>
            /// Adds a doctor to the department’s list of doctors.
            /// </summary>
            public void AddDoctor(Doctor doctor)
            {
                if (doctor != null)
                    Doctors.Add(doctor);
            }

            /// <summary>
            /// Adds a nurse to the department’s list of nurses.
            /// </summary>
            public void AddNurse(Nurse nurse)
            {
                if (nurse != null)
                    Nurses.Add(nurse);
            }

            /// <summary>
            /// Displays information about the department, doctors, and nurses.
            /// </summary>
            public void DisplayDepartmentDetails()
            {
                Console.WriteLine($"\n Department: {DepartmentName}");
                Console.WriteLine($" Head Doctor: {HeadDoctor.Name}");

                Console.WriteLine("\n--- Doctors ---");
                foreach (var doc in Doctors)
                    Console.WriteLine($"• {doc.Name} ({doc.Specialization})");

                Console.WriteLine("\n--- Nurses ---");
                foreach (var nurse in Nurses)
                    Console.WriteLine($"• {nurse.Name} (Shift Hours: {nurse.ShiftHours})");
            }
        }
    }

}
