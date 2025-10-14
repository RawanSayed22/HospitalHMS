using HospitalHMS.Models;
using HospitalHMS.Models.HospitalHMS.Models;
using HospitalHMS.Services;
using HospitalHMS.Utilities;

namespace HospitalHMS
{
    internal class Program
    {
        /// <summary>
        /// Entry point of the Hospital Management System console application.
        /// Handles menus and user interaction.
        /// </summary>
            static void Main(string[] args)
            {
                // Display title
                Utility.Title("🏥 Welcome to Hospital Management System");
                Console.WriteLine();

                // Initialize hospital with sample data
                InitializeData();

                // Main Menu
                int choice;
                do
                {
                    Utility.PrintSeparator('=');
                    Console.WriteLine("Main Menu:");
                    Console.WriteLine("1. Manage Doctors");
                    Console.WriteLine("2. Manage Patients");
                    Console.WriteLine("3. Manage Departments");
                    Console.WriteLine("4. Manage Rooms");
                    Console.WriteLine("5. Billing");
                    Console.WriteLine("6. View Logs");
                    Console.WriteLine("0. Exit");
                    Console.Write("Enter your choice: ");
                    choice = int.TryParse(Console.ReadLine(), out int num) ? num : -1;

                    switch (choice)
                    {
                        case 1: ManageDoctors(); break;
                        case 2: ManagePatients(); break;
                        case 3: ManageDepartments(); break;
                        case 4: ManageRooms(); break;
                        case 5: ManageBilling(); break;
                        case 6: ViewLogs(); break;
                        case 0: Console.WriteLine("Exiting system..."); break;
                        default: Console.WriteLine("Invalid choice! Try again."); break;
                    }

                } while (choice != 0);
            }

            // 🔹 Load initial sample data
            static void InitializeData()
            {
                var doc1 = new Doctor("DOC-1001", "Dr. Ahmed", 40, Gender.Male, "Cardiology", 20000);
                var doc2 = new Doctor("DOC-1002", "Dr. Sara", 35, Gender.Female, "Neurology", 18000);
                var nurse1 = new Nurse("NUR-2001", "Nurse Mona", 28, Gender.Female, 170);
                var dep = new Department("Cardiology", doc1);
                dep.AddDoctor(doc1);
                dep.AddNurse(nurse1);

                Hospital.Doctors.AddRange(new[] { doc1, doc2 });
                Hospital.Nurses.Add(nurse1);
                Hospital.Departments.Add(dep);

                Utility.RecordAction("System initialized with default data.");
            }

            // 🔹 Manage Doctors
            static void ManageDoctors()
            {
                Console.WriteLine("\n=== Doctor Management ===");
                Console.WriteLine("1. List Doctors");
                Console.WriteLine("2. Add Doctor");
                Console.WriteLine("3. Search Doctor by Specialization");
                Console.Write("Choose: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        foreach (var d in Hospital.Doctors)
                            d.DisplayInfo();
                        break;

                    case "2":
                        Console.Write("Enter Name: ");
                        string name = Console.ReadLine();
                        Console.Write("Enter Age: ");
                        int age = int.Parse(Console.ReadLine());
                        Console.Write("Enter Gender (0=Male,1=Female,2=Other): ");
                        Gender gender = (Gender)int.Parse(Console.ReadLine());
                        Console.Write("Enter Specialization: ");
                        string spec = Console.ReadLine();
                        Console.Write("Enter Salary: ");
                        decimal salary = decimal.Parse(Console.ReadLine());

                        string id = Utility.GenerateId("DOC");
                        var doctor = new Doctor(id, name, age, gender, spec, salary);
                        Hospital.Doctors.Add(doctor);
                        Utility.RecordAction($"Doctor added: {id} - {name}, {spec}");
                        Console.WriteLine("Doctor added successfully!");
                        break;

                    case "3":
                        Console.Write("Enter specialization: ");
                        string specialization = Console.ReadLine();
                        var results = Hospital.SearchDoctorBySpecialization(specialization);
                        foreach (var d in results)
                            d.DisplayInfo();
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }

            // 🔹 Manage Patients
            static void ManagePatients()
            {
                Console.WriteLine("\n=== Patient Management ===");
                Console.WriteLine("1. Add Patient");
                Console.WriteLine("2. List Patients");
                Console.WriteLine("3. Discharge Patient");
                Console.Write("Choose: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Name: ");
                        string name = Console.ReadLine();
                        Console.Write("Enter Age: ");
                        int age = int.Parse(Console.ReadLine());
                        Console.Write("Enter Gender (0=Male,1=Female,2=Other): ");
                        Gender gender = (Gender)int.Parse(Console.ReadLine());
                        Console.Write("Enter Disease: ");
                        string disease = Console.ReadLine();

                        string id = Utility.GenerateId("PAT");
                        var patient = new Patient(id, name, age, gender, disease);
                        Hospital.Patients.Add(patient);
                        Utility.RecordAction($"Patient added: {id} - {name}, Disease: {disease}");
                        Console.WriteLine("Patient added successfully!");
                        break;

                    case "2":
                        foreach (var p in Hospital.Patients)
                            p.DisplayInfo();
                        break;

                    case "3":
                        Console.Write("Enter Patient ID: ");
                        string pid = Console.ReadLine();
                        var pat = Hospital.Patients.FirstOrDefault(p => p.Id == pid);
                        if (pat != null && pat.IsAdmitted)
                        {
                            pat.Discharge(DateTime.Now);
                            Utility.RecordAction($"Patient discharged: {pid}");
                            Console.WriteLine("Patient discharged successfully!");
                        }
                        else
                            Console.WriteLine("Patient not found or not admitted.");
                        break;
                }
            }

            // 🔹 Manage Departments
            static void ManageDepartments()
            {
                Console.WriteLine("\n=== Department Management ===");
                foreach (var dep in Hospital.Departments)
                    dep.DisplayDepartmentDetails();
            }

            // 🔹 Manage Rooms
            static void ManageRooms()
            {
                Console.WriteLine("\n=== Room Management ===");
                Console.WriteLine("1. List Rooms");
                Console.WriteLine("2. Book Room");
                Console.WriteLine("3. Release Room");
                Console.Write("Choose: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        foreach (var r in Hospital.Rooms)
                            Console.WriteLine(r);
                        break;
                    case "2":
                        var roomNum = Hospital.BookAnyAvailableRoom();
                        Console.WriteLine(roomNum != null
                            ? $"Room {roomNum} booked successfully!"
                            : "No available rooms!");
                        break;
                    case "3":
                        Console.Write("Enter room number to release: ");
                        int rn = int.Parse(Console.ReadLine());
                        if (Hospital.ReleaseRoom(rn))
                            Console.WriteLine("Room released successfully!");
                        else
                            Console.WriteLine("Room not found or already free.");
                        break;
                }
            }

            // 🔹 Manage Billing
            static void ManageBilling()
            {
                Console.Write("Enter Patient ID: ");
                string pid = Console.ReadLine();
                var patient = Hospital.Patients.FirstOrDefault(p => p.Id == pid);
                if (patient == null)
                {
                    Console.WriteLine("Patient not found.");
                    return;
                }

                var bill = new Billing(patient);
                bill.AddItem(BillItemType.Consultation, "Doctor Visit", 500);
                bill.AddItem(BillItemType.RoomCharge, "Room stay", 1000);

                bill.PrintInvoice();
                Utility.RecordAction($"Invoice generated for {pid} - Total: {bill.CalculateBill()}");
            }

            // 🔹 View Logs
            static void ViewLogs()
            {
                Console.WriteLine("\n=== System Logs ===");
                string path = "log.txt";
                if (System.IO.File.Exists(path))
                {
                    foreach (var line in System.IO.File.ReadAllLines(path))
                        Console.WriteLine(line);
                }
                else
                    Console.WriteLine("No logs found.");
            }
        }
    }

