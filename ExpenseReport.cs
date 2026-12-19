using System;
using System.Collections.Generic;
using System.Linq;

namespace miniproject
{
    public class ExpenseReport
    {
        public void CategoryReport(List<Expense> expenses)
        {
            var report = expenses
                .Where(e =>
                    e.Date.Month == DateTime.Now.Month &&
                    e.Date.Year == DateTime.Now.Year)
                .GroupBy(e => e.Category);

            Console.WriteLine("\nCATEGORY-WISE REPORT");

            foreach (var item in report)
            {
                Console.WriteLine(
                    item.Key + " : Rs. " +
                    item.Sum(e => e.Amount));
            }
        }
        public void DailyExpenseReport(List<Expense> expenses)
        {
            Console.WriteLine("\nDAILY EXPENSE REPORT");

            var report = expenses
                .Where(e => e.Date.Month == DateTime.Now.Month
                         && e.Date.Year == DateTime.Now.Year)
                .GroupBy(e => e.Date.Date)
                .OrderByDescending(g => g.Key);

            foreach (var item in report)
            {
                Console.WriteLine(
                    item.Key.ToString("dd-MM-yyyy") +
                    " : Rs. " + item.Sum(e => e.Amount));
            }
        }
        public void HighestExpense(List<Expense> expenses)
        {
            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses available.");
                return;
            }

            Expense highest = expenses
                .OrderByDescending(e => e.Amount)
                .First();

            Console.WriteLine("\nHIGHEST EXPENSE");
            Console.WriteLine("Title : " + highest.Title);
            Console.WriteLine("Category : " + highest.Category);
            Console.WriteLine("Amount : Rs. " + highest.Amount);
            Console.WriteLine("Date : " + highest.Date.ToString("dd-MM-yyyy"));
        }
        public void MonthlyReport(
            List<Expense> expenses,
            decimal income,
            decimal savings)
        {
            decimal total = expenses
                .Where(e =>
                    e.Date.Month == DateTime.Now.Month &&
                    e.Date.Year == DateTime.Now.Year)
                .Sum(e => e.Amount);

            decimal budget = income - savings;
            decimal remaining = budget - total;

            Console.WriteLine("\nMONTHLY FINANCIAL REPORT");

            Console.WriteLine("Monthly Income : Rs. " + income);
            Console.WriteLine("Fixed Savings : Rs. " + savings);
            Console.WriteLine("Expense Budget : Rs. " + budget);
            Console.WriteLine("Total Expenses : Rs. " + total);
            Console.WriteLine("Remaining Budget : Rs. " + remaining);
        }
    }
}