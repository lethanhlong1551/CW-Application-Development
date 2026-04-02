using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace CW1
{
    // 1. OBJECT-ORIENTED CLASSES 
    public class Person
    {
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        public virtual void Display()
        {
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine($"Name: {Name} | Role: {Role}");
            Console.WriteLine($"Phone: {Telephone} | Email: {Email}");
        }
    }

    public class Teacher : Person
    {
        public decimal Salary { get; set; }
        public string Subject1 { get; set; }
        public string Subject2 { get; set; } // Optional as per user request
        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Salary: {Salary} | Subject 1: {Subject1} | Subject 2: {(string.IsNullOrEmpty(Subject2) ? "N/A" : Subject2)}");
        }
    }

    public class Admin : Person
    {
        public decimal Salary { get; set; }
        public string EmploymentType { get; set; }
        public int WorkingHours { get; set; }
        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Salary: {Salary} | Type: {EmploymentType} | Hours: {WorkingHours}");
        }
    }

    public class Student : Person
    {
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }
        public string Subject3 { get; set; }
        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Subjects: {Subject1}, {Subject2}, {Subject3}");
        }
    }

    // 2. DATA MANAGEMENT (JSON Persistence)
    public static class ProgramData
    {
        public static List<Person> People = new List<Person>();
        private static string filePath = @"D:\hoc tap\Application Development\CW\CWdata.json";

        public static void Save()
        {
            try
            {
                string directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
                var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };
                File.WriteAllText(filePath, JsonConvert.SerializeObject(People, Newtonsoft.Json.Formatting.Indented, settings));
            }
            catch (Exception ex) { Console.WriteLine("Save Error: " + ex.Message); }
        }

        public static void Load()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };
                    People = JsonConvert.DeserializeObject<List<Person>>(File.ReadAllText(filePath), settings) ?? new List<Person>();
                }
                catch { People = new List<Person>(); }
            }
        }
    }

    // 3. CONSOLE UI & LOGIC
    class Program
    {
        static void Main(string[] args)
        {
            ProgramData.Load();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("======= DESKTOP INFORMATION SYSTEM =======");
                Console.WriteLine("1. Add Data | 2. View All | 3. By Role | 4. Search Name | 5. Edit | 6. Delete | 7. Exit");
                Console.Write("\nSelect option (1-7): ");
                string choice = Console.ReadLine();
                if (choice == "7") break;

                switch (choice)
                {
                    case "1": AddRecord(); break;
                    case "2": ShowList(ProgramData.People); break;
                    case "3": ShowByRole(); break;
                    case "4": SearchRecord(); break;
                    case "5": EditRecord(); break;
                    case "6": DeleteRecord(); break;
                }
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        // Fix: Added loop to prevent empty search and allow re-entry
        static void SearchRecord()
        {
            while (true)
            {
                Console.Write("\nEnter name to search (or type 'back' to cancel): ");
                string searchName = Console.ReadLine();

                if (searchName.ToLower() == "back") return;

                if (string.IsNullOrWhiteSpace(searchName))
                {
                    Console.WriteLine("Error: Search query cannot be empty! Please try again.");
                    continue; // Stay in the loop
                }

                var results = ProgramData.People
                    .Where(p => p.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                Console.WriteLine($"\n--- Search Results for '{searchName}' ---");
                if (results.Count > 0)
                {
                    ShowList(results);
                    break; // Success, exit loop
                }
                else
                {
                    Console.WriteLine("No records matching that name were found.");
                    break; // Finished searching, exit loop
                }
            }
        }

        // Fix: Added loop to force Role selection
        static void AddRecord()
        {
            string r = "";
            while (r != "1" && r != "2" && r != "3")
            {
                Console.WriteLine("\nSelect Role: 1. Teacher | 2. Admin | 3. Student");
                Console.Write("Your choice: ");
                r = Console.ReadLine();
                if (r != "1" && r != "2" && r != "3")
                    Console.WriteLine("Invalid selection! Please choose 1, 2, or 3.");
            }

            string name = ReadRequiredString("Name: ");
            string phone = ReadPhone("Telephone (Digits only): ");
            string email = ReadRequiredString("Email: ");

            if (r == "1")
            {
                var t = new Teacher { Name = name, Telephone = phone, Email = email, Role = "Teacher" };
                t.Salary = ReadDecimal("Salary: ");
                t.Subject1 = ReadRequiredString("Subject 1: ");
                Console.Write("Subject 2 (Optional - press Enter to skip): ");
                t.Subject2 = Console.ReadLine();
                ProgramData.People.Add(t);
            }
            else if (r == "2")
            {
                var a = new Admin { Name = name, Telephone = phone, Email = email, Role = "Admin" };
                a.Salary = ReadDecimal("Salary: ");
                a.EmploymentType = ReadRequiredString("Type (Full-time/Part-time): ");
                a.WorkingHours = ReadInt("Working Hours: ");
                ProgramData.People.Add(a);
            }
            else if (r == "3")
            {
                var s = new Student { Name = name, Telephone = phone, Email = email, Role = "Student" };
                s.Subject1 = ReadRequiredString("Subject 1: ");
                s.Subject2 = ReadRequiredString("Subject 2: "); // Student subjects are usually required 
                s.Subject3 = ReadRequiredString("Subject 3: ");
                ProgramData.People.Add(s);
            }
            ProgramData.Save();
            Console.WriteLine("Added successfully!");
        }

        // --- REMAINDING FUNCTIONS (View, Edit, Delete, Helpers) ---
        static void ShowByRole()
        {
            Console.Write("Enter Role to filter (Teacher/Admin/Student): ");
            string roleInput = Console.ReadLine();
            var filtered = ProgramData.People.Where(p => p.Role.Equals(roleInput, StringComparison.OrdinalIgnoreCase)).ToList();
            ShowList(filtered);
        }

        static void EditRecord()
        {
            ShowList(ProgramData.People);
            int id = ReadInt("\nEnter ID to edit: ");
            if (id >= 0 && id < ProgramData.People.Count)
            {
                var p = ProgramData.People[id];
                Console.WriteLine($"\nEditing {p.Name}. Press Enter to skip (keep current value).");
                p.Name = UpdateField("Name", p.Name);
                p.Telephone = UpdatePhoneField("Telephone", p.Telephone);
                p.Email = UpdateField("Email", p.Email);

                if (p is Teacher t)
                {
                    t.Salary = UpdateDecimalField("Salary", t.Salary);
                    t.Subject1 = UpdateField("Subject 1", t.Subject1);
                    t.Subject2 = UpdateField("Subject 2", t.Subject2);
                }
                else if (p is Admin a)
                {
                    a.Salary = UpdateDecimalField("Salary", a.Salary);
                    a.EmploymentType = UpdateField("Type", a.EmploymentType);
                    a.WorkingHours = UpdateIntField("Working Hours", a.WorkingHours);
                }
                else if (p is Student s)
                {
                    s.Subject1 = UpdateField("Subject 1", s.Subject1);
                    s.Subject2 = UpdateField("Subject 2", s.Subject2);
                    s.Subject3 = UpdateField("Subject 3", s.Subject3);
                }
                ProgramData.Save();
                Console.WriteLine("\nEdit successful!");
            }
            else Console.WriteLine("ID not found.");
        }

        // --- HELPERS (Keep these to prevent crashes) ---
        static string UpdateField(string label, string current)
        {
            Console.Write($"{label} [{current}]: ");
            string input = Console.ReadLine();
            return string.IsNullOrWhiteSpace(input) ? current : input;
        }

        static string UpdatePhoneField(string label, string current)
        {
            while (true)
            {
                Console.Write($"{label} [{current}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) return current;
                if (input.All(char.IsDigit)) return input;
                Console.WriteLine("Error: Digits only!");
            }
        }

        static decimal UpdateDecimalField(string label, decimal current)
        {
            while (true)
            {
                Console.Write($"{label} [{current}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) return current;
                if (decimal.TryParse(input, out decimal val)) return val;
                Console.WriteLine("Error: Invalid number!");
            }
        }

        static int UpdateIntField(string label, int current)
        {
            while (true)
            {
                Console.Write($"{label} [{current}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) return current;
                if (int.TryParse(input, out int val)) return val;
                Console.WriteLine("Error: Invalid integer!");
            }
        }

        static string ReadRequiredString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) return input;
                Console.WriteLine("Error: Field cannot be empty!");
            }
        }

        static string ReadPhone(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrEmpty(input) && input.All(char.IsDigit)) return input;
                Console.WriteLine("Error: Digits only!");
            }
        }

        static decimal ReadDecimal(string prompt)
        {
            decimal val;
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out val)) return val;
                Console.WriteLine("Error: Invalid number!");
            }
        }

        static int ReadInt(string prompt)
        {
            int val;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out val)) return val;
                Console.WriteLine("Error: Invalid integer!");
            }
        }

        static void ShowList(List<Person> list)
        {
            if (!list.Any()) Console.WriteLine("No records found.");
            for (int i = 0; i < list.Count; i++)
            {
                Console.Write($"ID: {i} ");
                list[i].Display();
            }
        }

        static void DeleteRecord()
        {
            ShowList(ProgramData.People);
            int id = ReadInt("\nEnter ID to delete: ");
            if (id >= 0 && id < ProgramData.People.Count)
            {
                var p = ProgramData.People[id];
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[CONFIRM] Delete: {p.Name} ({p.Role})? (y/n)");
                Console.ResetColor();
                if (Console.ReadLine().ToLower() == "y")
                {
                    ProgramData.People.RemoveAt(id);
                    ProgramData.Save();
                    Console.WriteLine("Deleted!");
                }
            }
            else Console.WriteLine("ID not found.");
        }
    }
}