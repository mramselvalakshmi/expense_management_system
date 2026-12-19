using System;
using System.Collections.Generic;
using System.Linq;

namespace miniproject
{
    public class ExpenseManager
    {
        private List<Expense> expenses =
            new List<Expense>();

        public List<Expense> GetAll()
        {
            return expenses;
        }

        public void SetExpenses(List<Expense> data)
        {
            expenses = data;
        }

        public void AddExpense(Expense expense)
        {
            expense.Id = expenses.Count == 0
                ? 1 : expenses.Max(e => e.Id) + 1;

            expenses.Add(expense);
        }

        public Expense FindExpense(int id)
        {
            Expense expense =
                expenses.FirstOrDefault(e => e.Id == id);

            if (expense == null)
                throw new ExpenseNotFoundException(
                    "Expense not found.");

            return expense;
        }

        public void UpdateExpense(
            int id, string title, string category,
            decimal amount, DateTime date)
        {
            Expense expense = FindExpense(id);

            expense.Title = title;
            expense.Category = category;
            expense.Amount = amount;
            expense.Date = date;
        }

        public void DeleteExpense(int id)
        {
            Expense expense = FindExpense(id);
            expenses.Remove(expense);
        }

        public List<Expense> SearchExpense(string keyword)
        {
            return expenses.Where(e =>
                e.Title.IndexOf(keyword,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                e.Category.IndexOf(keyword,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                e.Id.ToString() == keyword).ToList();
        }
    }
}