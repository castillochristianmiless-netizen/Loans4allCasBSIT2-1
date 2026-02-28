using System;

class Loansforall
{
    static List<int> Loanslds = new List<int>();
    static List<string> borrowersNames = new List<string>();
    static List<double> amounts = new List<double>();
    static List<DateTime> dueDates = new List<DateTime>();
    static List<string> Statuses = new List<string>();
        static int nextld = 1;
    static void Main()
    {
        while (true) {
            Console.WriteLine("-=-=- Welcome to Loansforall! -=-=-");
            Console.WriteLine("1. Add loan");
            Console.WriteLine("2. View loans");
            Console.WriteLine("3. Update loan");
            Console.WriteLine("4. Delete loan");
            Console.WriteLine("5. Check notifications");
            Console.WriteLine("6. Exit");
            Console.Write("Choose an option: ");

            Console.Write("Choose option: ");
            int choice=Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case '1':AddLoan();break;
                case '2':ViewLoans();break;
                case '3':UpdateLoan();break;
                case '4':DeleteLoan();break;
                case '5':CheckNotifications();break;
                case '6':WriteLine("Exiting..."); return;
                default:Console.WriteLine("Invalid option. Please try again.\n");break;
            }

        }

    }
    static void AddLoan()
    {
        Console.Write("Enter borrower's name: ");
        string name = Console.ReadLine();

        Console.Write("Enter loan amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter due date (yyyy-mm-dd): ");
        DateTime dueDate = DateTime.Parse(Console.ReadLine());

        Loanslds.Add(nextld++);
        borrowersNames.Add(name);
        amounts.Add(amount);
        dueDates.Add(dueDate);
        Statuses.Add("Active");

        Console.WriteLine("Loan added successfully!\n");
    }
    static void ViewLoans()
    {
        if (Loanslds.Count == 0)
        {
            Console.WriteLine("No loans to display.\n");
            return;
        }
        for (int i = 0; i < Loanslds.Count; i++)
        {
            UpdateStatus(i);
            Console.WriteLine($"ID: {Loanslds[i]}\n Name: {borrowersNames[i]}\n Amount: {amounts[i]}\n Due Date: {dueDates[i].ToShortDateString()}\n Status: {Statuses[i]}\n");
        }
        Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
    }
    static void UpdateLoan() {
        Console.Write("Enter Loan ID to update: ");
        int id = Convert.ToInt32(Console.ReadLine());
        int index = Loanslds.IndexOf(id);
        if (index == -1)
        {
            Console.WriteLine("Loan ID not found.\n");
            return;
        }
        Console.Write("New name: ");
        borrowersNames[index] = Console.ReadLine();
        Console.Write("New amount: ");
        amounts[index] = Convert.ToDouble(Console.ReadLine());
        Console.Write("New due date (yyyy-mm-dd): ");
        dueDates[index] = DateTime.Parse(Console.ReadLine());
        Console.Write("Mark as paid? (yes/no)");
        string paid = Console.ReadLine().ToLower();
        if (paid == "yes")
        {
            Statuses[index] = "Paid";
            Console.WriteLine("Loan updated as paid!\n");
        }
    }
    //next in making is deleteloans and checknotifications
}