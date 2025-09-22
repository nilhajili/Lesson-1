using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

class Program
{
    static void Main()
    {
        List<string> blackList = new List<string>();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== Console Task Manager =====");
            Console.WriteLine("1. List all processes");
            Console.WriteLine("2. Start process by name");
            Console.WriteLine("3. Kill process by Id");
            Console.WriteLine("4. Kill processes by name");
            Console.WriteLine("5. Add to Blacklist");
            Console.WriteLine("6. Remove from Blacklist");
            Console.WriteLine("7. Exit");
            Console.Write("Choose an option: ");

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    ListProcesses();
                    break;
                case "2":
                    StartProcessByName();
                    break;
                case "3":
                    KillProcessById();
                    break;
                case "4":
                    KillProcessesByName();
                    break;
                case "5":
                    AddToBlacklist();
                    break;
                case "6":
                    RemoveFromBlacklist();
                    break;
                case "7":
                    return;
                default:
                    Console.WriteLine("Invalid option");
                    break;
            }

            Console.WriteLine("\nPress any key to continue");
            Console.ReadKey();
        }
        

        void ListProcesses()
        {
            Console.WriteLine("\nRunning Processes:");
            var processes = Process.GetProcesses().OrderBy(p => p.ProcessName);
            foreach (var process in processes)
            {
                Console.WriteLine($"ID: {process.Id}, Name: {process.ProcessName}");
            }
        }

        void StartProcessByName()
        {
            Console.Write("\nEnter process name to start: ");
            string name = Console.ReadLine();
            if (blackList.Contains(name.ToLower()))
            {
                Console.WriteLine("This process is blacklisted and cannot be started");
                return;
            }

            try
            {
                Process.Start(name);
                Console.WriteLine($"{name} started successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting process: {ex.Message}");
            }
        }

        void KillProcessById()
        {
            Console.Write("\nEnter process ID to kill: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                try
                {
                    Process.GetProcessById(id).Kill();
                    Console.WriteLine($"Process {id} killed successfully");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID");
            }
        }

        void KillProcessesByName()
        {
            Console.Write("\nEnter process name to kill: ");
            string name = Console.ReadLine();
            var processes = Process.GetProcessesByName(name);
            if (processes.Length == 0)
            {
                Console.WriteLine("No processes found with this name");
                return;
            }

            foreach (var process in processes)
            {
                try
                {
                    process.Kill();
                    Console.WriteLine($"Process {process.Id} killed successfully");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error killing process {process.Id}: {ex.Message}");
                }
            }
        }

        void AddToBlacklist()
        {
            Console.Write("\nEnter process name to blacklist: ");
            string name = Console.ReadLine().ToLower();
            if (!blackList.Contains(name))
            {
                blackList.Add(name);
                Console.WriteLine($"{name} added to blacklist");
            }
            else
            {
                Console.WriteLine("Process already in blacklist");
            }
        }

        void RemoveFromBlacklist()
        {
            Console.Write("\nEnter process name to remove from blacklist: ");
            string name = Console.ReadLine().ToLower();
            if (blackList.Contains(name))
            {
                blackList.Remove(name);
                Console.WriteLine($"{name} removed from blacklist");
            }
            else
            {
                Console.WriteLine("Process not found in blacklist");
            }
        }
    }
}
