using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Globalization;
public class Loan
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Amount { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
public class Loansforall
{
    static List<Loan> loans = new List<Loan>();
    static int nextId = 1;
    static string filePath = "loans.json";
    static void Main()
    {
        LoadFromFile();

        while (true)
        {
            Console.WriteLine("-=-=- Welcome to Loansforall! -=-=-");
            Console.WriteLine("1. Add loan");
            Console.WriteLine("2. View loans");
            Console.WriteLine("3. Update loan");
            Console.WriteLine("4. Delete loan");
            Console.WriteLine("5. Check notifications");
            Console.WriteLine("6. Exit");

            int choice = ReadInt("Choose option: ");
            Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-\n");

            switch (choice)
            {
                case 1: AddLoan(); break;
                case 2: ViewLoans(); break;
                case 3: UpdateLoan(); break;
                case 4: DeleteLoan(); break;
                case 5: CheckNotifications(); break;
                case 6: Console.WriteLine("Exiting..."); return;
                default: Console.WriteLine("Invalid option.\n"); break;
            }

            Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-\n");
        }
    }
    static void SaveToFile()
    {
        string json = JsonSerializer.Serialize(loans, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }
    static void LoadFromFile()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            loans = JsonSerializer.Deserialize<List<Loan>>(json) ?? new List<Loan>();
            if (loans.Count > 0)
                nextId = loans[^1].Id + 1;
        }
    }
    static void AddLoan()
    {
        string name = ReadNonEmptyString("Enter borrower's name: ");

        double amount = ReadDouble("Enter loan amount: ");

        DateTime dueDate = ReadDate("Enter due date (yyyy-mm-dd): ");

        loans.Add(new Loan
        {
            Id = nextId++,
            Name = name,
            Amount = amount,
            DueDate = dueDate,
            Status = "Active"
        });

        SaveToFile();
        Console.WriteLine("Loan added successfully!\n");
    }

    static void ViewLoans()
    {
        if (loans.Count == 0)
        {
            Console.WriteLine("No loans to display.\n");
            return;
        }

        foreach (var loan in loans)
        {
            UpdateStatus(loan);

            Console.WriteLine($"ID: {loan.Id}");
            Console.WriteLine($"Name: {loan.Name}");
            Console.WriteLine($"Amount: {loan.Amount}");
            Console.WriteLine($"Due Date: {loan.DueDate.ToShortDateString()}");
            Console.WriteLine($"Status: {loan.Status}\n");
        }
    }

    static void UpdateLoan()
    {
        int id = ReadInt("Enter Loan ID to update: ");

        var loan = loans.Find(l => l.Id == id);

        if (loan == null)
        {
            Console.WriteLine("Loan ID not found.\n");
            return;
        }

        loan.Name = ReadNonEmptyString("New name: ");

        loan.Amount = ReadDouble("New amount: ");

        loan.DueDate = ReadDate("New due date (yyyy-mm-dd): ");

        string paid = ReadNonEmptyString("Mark as paid? (yes/no): ").ToLower();

        if (paid == "yes")
            loan.Status = "Paid";

        SaveToFile();
        Console.WriteLine("Loan updated!\n");
    }

    static void DeleteLoan()
    {
        int id = ReadInt("Enter Loan ID: ");

        var loan = loans.Find(l => l.Id == id);

        if (loan == null)
        {
            Console.WriteLine("Loan ID not found.\n");
            return;
        }

        loans.Remove(loan);
        SaveToFile();

        Console.WriteLine("Loan deleted successfully!\n");
    }

    static void UpdateStatus(Loan loan)
    {
        if (loan.Status != "Paid")
        {
            if (DateTime.Now > loan.DueDate)
                loan.Status = "Overdue";
            else
                loan.Status = "Active";
        }
    }

    static void CheckNotifications()
    {
        Console.WriteLine("\n=== Notifications ===");

        foreach (var loan in loans)
        {
            UpdateStatus(loan);

            if (loan.Status == "Overdue")
                Console.WriteLine($"ID: {loan.Id} is OVERDUE!");

            else if ((loan.DueDate - DateTime.Now).TotalDays <= 2 && loan.Status == "Active")
                Console.WriteLine($"ID: {loan.Id} is due soon!");
        }

        Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-\n");
    }

    
    static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input;
            Console.WriteLine("Input is required. Please try again.");
        }
    }

    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int value))
                return value;
            Console.WriteLine("Please enter a valid integer.");
        }
    }

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                return value;
            Console.WriteLine("Please enter a valid number (use dot as decimal separator).");
        }
    }

    static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (DateTime.TryParse(input, out DateTime dt))
                return dt;
            Console.WriteLine("Please enter a valid date (e.g. 2023-12-31).");
        }
    }
}
