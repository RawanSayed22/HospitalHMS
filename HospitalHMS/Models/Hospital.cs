using HospitalHMS.Models.HospitalHMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalHMS.Models
{
    /// <summary>
    /// Represents the hospital itself — stores all departments, doctors, nurses, patients, and rooms.
    /// </summary>
    public static class Hospital
    {
        public static List<Department> Departments { get; private set; }
        public static List<Doctor> Doctors { get; private set; }
        public static List<Nurse> Nurses { get; private set; }
        public static List<Patient> Patients { get; private set; }
        public static List<Room> Rooms { get; private set; }

        static Hospital()
        {
            // Initialize Rooms with default values
            Rooms = new List<Room>
            {
                new Room(101, RoomType.General, false),
                new Room(102, RoomType.General, false),
                new Room(201, RoomType.ICU, false),
                new Room(202, RoomType.ICU, false),
                new Room(301, RoomType.Private, false),
                new Room(302, RoomType.Private, false)
            };

            // Initialize empty lists
            Departments = new List<Department>();
            Doctors = new List<Doctor>();
            Nurses = new List<Nurse>();
            Patients = new List<Patient>();
        }

        public static void AddDepartment(Department dep)
        {
            if (dep != null)
                Departments.Add(dep);
        }

        public static IEnumerable<Department> ListDepartments()
        {
            return Departments;
        }

        public static IEnumerable<Doctor> SearchDoctorBySpecialization(string spec)
        {
            return Doctors.FindAll(d =>
                d.Specialization.Equals(spec, StringComparison.OrdinalIgnoreCase));
        }

        public static int? BookAnyAvailableRoom(RoomType? preferred = null)
        {
            for (int i = 0; i < Rooms.Count; i++)
            {
                var room = Rooms[i];
                if (!room.IsOccupied && (preferred == null || room.Type == preferred))
                {
                    Rooms[i] = room.Book();
                    return room.RoomNumber;
                }
            }
            return null;
        }

        public static bool ReleaseRoom(int roomNumber)
        {
            for (int i = 0; i < Rooms.Count; i++)
            {
                var room = Rooms[i];
                if (room.RoomNumber == roomNumber && room.IsOccupied)
                {
                    Rooms[i] = room.Release();
                    return true;
                }
            }
            return false;
        }
    }
}