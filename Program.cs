
using System;
using System.Collections.Generic;

namespace miniproject
{
    public class Program
    {
        public static void Main()
        {
            try
            {
                // Authentication

                AuthenticationService auth =
                    new AuthenticationService();

                bool loggedIn = false;

                while (!loggedIn)
                {
                    Console.WriteLine(
                        "\n======================================");

                    Console.WriteLine(
                        "  EXPENSE MANAGEMENT SYSTEM");

                    Console.WriteLine(
                        "======================================");

                    Console.WriteLine("1. Register");
                    Console.WriteLine("2. Login");
                    Console.WriteLine("3. Exit");

                    Console.WriteLine(
                        "======================================");

                    int choice;

                    Console.Write("Enter your choice: ");

                    if (!int.TryParse(
                        Console.ReadLine(), out choice))
                    {
                        Console.WriteLine(
                            "Invalid choice! Enter a number.");

                        continue;
                    }

                    switch (choice)
                    {
                        case 1:
                            Console.Write(
                                "Enter your name: ");

                            string name =
                                Console.ReadLine();

                            Console.Write(
                                "Enter your email: ");

                            string email =
                                Console.ReadLine();

                            Console.Write(
                                "Enter your password: ");

                            string password =
                                Console.ReadLine();

                            auth.Register(
                                name, email, password);

                            break;

                        case 2:
                            Console.Write(
                                "Enter your email: ");

                            string loginEmail =
                                Console.ReadLine();

                            Console.Write(
                                "Enter your password: ");

                            string loginPassword =
                                Console.ReadLine();

                            loggedIn = auth.Login(
                                loginEmail,
                                loginPassword);

                            break;

                        case 3:
                            Console.WriteLine(
                                "Application closed.");

                            return;

                        default:
                            Console.WriteLine(
                                "Invalid choice!");

                            break;
                    }
                }

                // Existing Expense Management System

                ExpenseFileStorage storage =
                    new ExpenseFileStorage();

                // Welcome message

                Console.WriteLine(
                    "\n======================================");

                Console.WriteLine(
                    "  WELCOME TO EXPENSE MANAGEMENT SYSTEM");

                Console.WriteLine(
                    "======================================");

                // Initial financial setup

                Console.WriteLine(
                    "\nINITIAL FINANCIAL SETUP");

                decimal income =
                    InputValidator.ReadAmount(
                        "Enter your monthly income: ");

                decimal savings =
                    InputValidator.ReadAmount(
                        "Enter your fixed monthly savings: ");

                // Validate savings

                while (savings >= income)
                {
                    Console.WriteLine(
                        "\nSavings must be less than income.");

                    savings =
                        InputValidator.ReadAmount(
                            "Enter your fixed monthly savings: ");
                }

                // Calculate monthly expense budget

                decimal monthlyBudget =
                    income - savings;

                // Save financial details

                storage.SaveSalary(income);

                storage.SaveGoal(savings);

                storage.SaveBudget(monthlyBudget);

                // Display financial summary

                Console.WriteLine(
                    "\n======================================");

                Console.WriteLine(
                    "       FINANCIAL SETUP COMPLETED");

                Console.WriteLine(
                    "======================================");

                Console.WriteLine(
                    "Monthly Income          : Rs. " +
                    income);

                Console.WriteLine(
                    "Fixed Monthly Savings   : Rs. " +
                    savings);

                Console.WriteLine(
                    "Monthly Expense Budget  : Rs. " +
                    monthlyBudget);

                Console.WriteLine(
                    "======================================");

                Console.WriteLine(
                    "\nPress any key to continue...");

                Console.ReadKey();

                // Do not clear the console

                Console.WriteLine("\n\n");

                // Load saved expenses

                List<Expense> expenses =
                    storage.LoadExpenses();

                // Create expense manager

                ExpenseManager manager =
                    new ExpenseManager();

                manager.SetExpenses(expenses);

                // Create expense service

                ExpenseService service =
                    new ExpenseService(
                        manager,
                        storage,
                        income,
                        savings);

                // Create console interface

                ConsoleUI ui =
                    new ConsoleUI(
                        service,
                        manager);

                // Run application

                ui.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "\nProgram error: " + ex.Message);
            }
        }
    }
}
