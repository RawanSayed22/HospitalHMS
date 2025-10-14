using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HospitalHMS.Models
{
    /// <summary>
    /// Abstract base class representing any person in the hospital.
    /// </summary>
    public abstract class Person
    {
        // Properties
        public string Id { get; protected set; }
        public string Name { get; protected set; }
        public int Age { get; protected set; }
        public Gender Gender { get; set; }

        /// <summary>
        /// Static constructor - runs once when the system starts.
        /// </summary>
        static Person()
        {
            Console.WriteLine("Hospital System Starting...");
        }

        /// <summary>
        /// Initializes a new Person with the provided details.
        /// </summary>
        public Person(string id, string name, int age, Gender gender)
        {
            if (age <= 0)
                throw new ArgumentException("Age must be greater than 0.");

            Id = id;
            Name = name;
            Age = age;
            Gender = gender;
        }

        /// <summary>
        /// Must be implemented by derived classes to display specific info.
        /// </summary>
        public abstract void DisplayInfo();

        /// <summary>
        /// Returns the role of the person. Can be overridden by derived classes.
        /// </summary>
        public virtual string GetRole()
        {
            return "Person";
        }
    }
}

