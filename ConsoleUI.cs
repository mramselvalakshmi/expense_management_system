
using System;
using System.Collections.Generic;

namespace miniproject
{
    public class ConsoleUI
    {
        private ExpenseService service;
        private ExpenseManager manager;
        private ExpenseReport report;

        public ConsoleUI(
            ExpenseService service,
            ExpenseManager manager)
        {
            this.service = service;
            this.manager = manager;
            report = new ExpenseReport();
        }

        public void Run()
        {
            int choice;

            // Display menu only once

            Console.WriteLine(
                "\n========== EXPENSE MANAGEMENT SYSTEM ==========");

            Console.WriteLine("1. Add Expense");
            Console.WriteLine("2. View All Expenses");
            Console.WriteLine("3. Update Expense");
            Console.WriteLine("4. Delete Expense");
            Console.WriteLine("5. View Financial Summary");
            Console.WriteLine("6. Category-wise Expense Report");
            Console.WriteLine("7. Monthly Financial Report");
            Console.WriteLine("8. Update Monthly Income");
            Console.WriteLine("9. Search Expense");
            Console.WriteLine("10. View Monthly Budget");
            Console.WriteLine("11. Update Fixed Savings");
            Console.WriteLine("12. View Fixed Savings");
            Console.WriteLine("13. Export Expense Report");
            Console.WriteLine("14. Exit");

            Console.WriteLine(
                "================================================");

            // Repeat operations without displaying menu again

            do
            {
                choice = InputValidator.ReadInt(
                    "\nEnter your choice: ");

                try
                {
                    switch (choice)
                    {
                        case 1:
                            AddExpense();
                            break;

                        case 2:
                            ViewExpenses();
                            break;

                        case 3:
                            UpdateExpense();
                            break;

                        case 4:
                            DeleteExpense();
                            break;

                        case 5:
                            service.ViewFinancialSummary();
                            break;

                        case 6:
                            report.CategoryReport(manager.GetAll());
                            break;

                        case 7:
                            report.DailyExpenseReport(manager.GetAll());
                            break;

                        case 8:
                            service.UpdateSalary(
                                InputValidator.ReadAmount(
                                    "Enter new monthly income: "));
                            break;

                        case 9:
                            SearchExpense();
                            break;

                        case 10:
                            report.HighestExpense(manager.GetAll());
                            break;

                        case 11:
                            service.SetSavingsGoal(
                                InputValidator.ReadAmount(
                                    "Enter new fixed savings: "));
                            break;

                        case 12:
                            service.ViewSavingsGoal();
                            break;

                        case 13:
                            service.ExportReport();
                            break;

                        case 14:
                            service.Save();

                            Console.WriteLine(
                                "\nThank you for using Expense Management System!");
                            break;

                        default:
                            Console.WriteLine(
                                "Invalid choice. Try again.");
                            break;
                    }
                }
                catch (ExpenseNotFoundException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }

            } while (choice != 14);
        }

        // Add expense

        private void AddExpense()
        {
            Expense expense = new Expense();

            expense.Title = InputValidator.ReadText(
                "Enter expense title: ");

            expense.Category = InputValidator.ReadText(
                "Enter category: ");

            expense.Amount = InputValidator.ReadAmount(
                "Enter amount: ");

            expense.Date = InputValidator.ReadDate();

            service.Add(expense);

            Console.WriteLine(
                "Expense added successfully!");
        }

        // View expenses


        private void ViewExpenses()
        {
            Console.WriteLine("\n==================== ALL EXPENSES ====================\n");

            List<Expense> expenses = manager.GetAll();

            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found.");
                return;
            }

            Console.WriteLine(
                "{0,-5} {1,-20} {2,-15} {3,-12} {4,-15}",
                "ID", "TITLE", "CATEGORY", "AMOUNT", "DATE");

            Console.WriteLine(
                "--------------------------------------------------------------------------");

            foreach (Expense e in expenses)
            {
                Console.WriteLine(
                    "{0,-5} {1,-20} {2,-15} {3,-12} {4,-15}",
                    e.Id,
                    e.Title,
                    e.Category,
                    "Rs. " + e.Amount,
                    e.Date.ToString("yyyy-MM-dd"));
            }

            Console.WriteLine(
                "--------------------------------------------------------------------------");
        }


        // Update expense

        private void UpdateExpense()
        {
            int id = InputValidator.ReadInt(
                "Enter expense ID: ");

            string title = InputValidator.ReadText(
                "Enter new title: ");

            string category = InputValidator.ReadText(
                "Enter new category: ");

            decimal amount = InputValidator.ReadAmount(
                "Enter new amount: ");

            DateTime date = InputValidator.ReadDate();

            service.Update(id, title, category, amount, date);

            Console.WriteLine(
                "Expense updated successfully!");
        }

        // Delete expense

        private void DeleteExpense()
        {
            int id = InputValidator.ReadInt(
                "Enter expense ID: ");

            service.Delete(id);

            Console.WriteLine(
                "Expense deleted successfully!");
        }

        // Search expense


        private void SearchExpense()
        {
            string keyword = InputValidator.ReadText(
                "Enter expense ID, title or category: ");

            List<Expense> results = service.Search(keyword);

            if (results.Count == 0)
            {
                Console.WriteLine("No matching expenses found.");
                return;
            }

            Console.WriteLine("\n==================== SEARCH RESULTS ====================\n");

            Console.WriteLine(
                "{0,-5} {1,-20} {2,-15} {3,-15} {4,-15}",
                "ID", "TITLE", "CATEGORY", "AMOUNT", "DATE");

            Console.WriteLine(
                "--------------------------------------------------------------------------");

            foreach (Expense e in results)
            {
                Console.WriteLine(
                    "{0,-5} {1,-20} {2,-15} {3,-15} {4,-15}",
                    e.Id,
                    e.Title,
                    e.Category,
                    "Rs. " + e.Amount,
                    e.Date.ToString("yyyy-MM-dd"));
            }

            Console.WriteLine(
                "--------------------------------------------------------------------------");
        }

    }
}
