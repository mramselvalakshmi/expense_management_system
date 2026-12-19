using System;
using System.Collections.Generic;
using System.Linq;

namespace miniproject
{
    public class ExpenseService
    {
        private ExpenseManager manager;
        private ExpenseFileStorage storage;

        private decimal income;
        private decimal savings;
        private decimal monthlyBudget;

        public ExpenseService(
            ExpenseManager manager,
            ExpenseFileStorage storage,
            decimal income,
            decimal savings)
        {
            this.manager = manager;
            this.storage = storage;

            this.income = income;
            this.savings = savings;

            monthlyBudget = income - savings;
        }

        // Calculate current month's expenses

        public decimal GetMonthlyTotal()
        {
            return manager.GetAll()
                .Where(e =>
                    e.Date.Month == DateTime.Now.Month &&
                    e.Date.Year == DateTime.Now.Year)
                .Sum(e => e.Amount);
        }

        // Calculate remaining expense budget

        public decimal GetRemainingBudget()
        {
            return monthlyBudget - GetMonthlyTotal();
        }

        // Get financial details

        public decimal GetSalary()
        {
            return income;
        }

        public decimal GetSavings()
        {
            return savings;
        }

        public decimal GetBudget()
        {
            return monthlyBudget;
        }

        // Add expense

        public void Add(Expense expense)
        {
            if (expense.Date.Month == DateTime.Now.Month &&
                expense.Date.Year == DateTime.Now.Year &&
                expense.Amount > GetRemainingBudget())
            {
                throw new Exception(
                    "Monthly budget exceeded! Remaining budget: Rs. " +
                    GetRemainingBudget());
            }

            manager.AddExpense(expense);

            Save();

            CheckBudgetAlert();
        }

        // Update expense

        public void Update(
            int id, string title, string category,
            decimal amount, DateTime date)
        {
            Expense oldExpense = manager.FindExpense(id);

            decimal available = GetRemainingBudget();

            if (oldExpense.Date.Month == DateTime.Now.Month &&
                oldExpense.Date.Year == DateTime.Now.Year)
            {
                available += oldExpense.Amount;
            }

            if (date.Month == DateTime.Now.Month &&
                date.Year == DateTime.Now.Year &&
                amount > available)
            {
                throw new Exception(
                    "Updated expense exceeds the monthly budget.");
            }

            manager.UpdateExpense(
                id, title, category, amount, date);

            Save();

            CheckBudgetAlert();
        }

        // Delete expense

        public void Delete(int id)
        {
            manager.DeleteExpense(id);

            Save();
        }

        // Search expense

        public List<Expense> Search(string keyword)
        {
            return manager.SearchExpense(keyword);
        }

        // Update monthly income


        // Update monthly income

        public void UpdateSalary(decimal newSalary)
        {
            if (newSalary <= savings)
            {
                throw new Exception(
                    "Monthly income must be greater than fixed savings.");
            }

            decimal newBudget = newSalary - savings;

            decimal currentMonthExpenses = GetMonthlyTotal();

            if (newBudget < currentMonthExpenses)
            {
                throw new Exception(
                    "New budget cannot be less than current month's expenses.");
            }

            // Update income and calculate new budget
            income = newSalary;
            monthlyBudget = newBudget;

            // Save updated financial details
            storage.SaveSalary(income);
            storage.SaveBudget(monthlyBudget);

            // Display updated financial summary
            Console.WriteLine("\nMONTHLY FINANCIAL DETAILS UPDATED");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Monthly Income  : Rs. " + income);
            Console.WriteLine("Fixed Savings   : Rs. " + savings);
            Console.WriteLine("New Expense Budget: Rs. " + monthlyBudget);
            Console.WriteLine("Remaining Budget: Rs. " + GetRemainingBudget());
            Console.WriteLine("----------------------------------");
        }

        // Update fixed savings

        public void SetSavingsGoal(decimal value)
        {
            decimal newBudget = income - value;

            if (value >= income)
            {
                throw new Exception(
                    "Savings must be less than monthly income.");
            }

            if (newBudget < GetMonthlyTotal())
            {
                throw new Exception(
                    "New savings amount is too high for existing expenses.");
            }

            savings = value;
            monthlyBudget = newBudget;

            storage.SaveGoal(savings);
            storage.SaveBudget(monthlyBudget);

            Console.WriteLine("Fixed savings updated successfully.");
            Console.WriteLine("New monthly budget: Rs. " +
                monthlyBudget);
        }

        // View complete financial summary

        public void ViewFinancialSummary()
        {
            decimal total = GetMonthlyTotal();
            decimal remaining = GetRemainingBudget();

            Console.WriteLine("\n========== FINANCIAL SUMMARY ==========");

            Console.WriteLine("Monthly Income       : Rs. " + income);
            Console.WriteLine("Fixed Monthly Savings: Rs. " + savings);
            Console.WriteLine("Monthly Expense Budget: Rs. " +
                monthlyBudget);
            Console.WriteLine("Total Expenses       : Rs. " + total);
            Console.WriteLine("Remaining Budget     : Rs. " + remaining);

            Console.WriteLine("=======================================");
        }

        // View monthly budget

        public void ViewBudget()
        {
            decimal total = GetMonthlyTotal();
            decimal remaining = GetRemainingBudget();

            Console.WriteLine("\nMONTHLY BUDGET STATUS");

            Console.WriteLine("Budget : Rs. " + monthlyBudget);
            Console.WriteLine("Spent : Rs. " + total);
            Console.WriteLine("Remaining : Rs. " + remaining);

            if (monthlyBudget > 0)
            {
                decimal percentage =
                    total / monthlyBudget * 100;

                Console.WriteLine(
                    "Used : " + percentage.ToString("F2") + "%");

                if (remaining < 0)
                    Console.WriteLine("WARNING: Budget exceeded!");
                else if (remaining == 0)
                    Console.WriteLine("Budget fully utilized.");
                else if (percentage >= 80)
                    Console.WriteLine("ALERT: 80% of budget used.");
                else
                    Console.WriteLine("You are within your budget.");
            }
        }

        // Budget alert

        public void CheckBudgetAlert()
        {
            if (monthlyBudget <= 0)
                return;

            decimal percentage =
                GetMonthlyTotal() / monthlyBudget * 100;

            if (percentage >= 100)
                Console.WriteLine("WARNING: Budget fully utilized!");
            else if (percentage >= 80)
                Console.WriteLine(
                    "ALERT: You have used 80% of your budget.");
        }

        // View fixed savings

        public void ViewSavingsGoal()
        {
            Console.WriteLine("\nFIXED SAVINGS DETAILS");

            Console.WriteLine("Monthly Income : Rs. " + income);
            Console.WriteLine("Fixed Savings : Rs. " + savings);

            Console.WriteLine(
                "Savings Percentage : " +
                (savings / income * 100).ToString("F2") + "%");

            Console.WriteLine(
                "Your savings remain fixed regardless of expenses.");
        }

        // Export report

        public void ExportReport()
        {
            storage.ExportCSV(manager.GetAll());

            Console.WriteLine(
                "Report exported to ExpenseReport.csv");
        }

        // Save expense records

        public void Save()
        {
            storage.SaveExpenses(manager.GetAll());
        }
    }
}