using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

namespace miniproject
{
    public class ExpenseFileStorage
    {
        private const string ExpenseFile = "expenses.txt";
        private const string SalaryFile = "salary.txt";
        private const string BudgetFile = "budget.txt";
        private const string GoalFile = "goal.txt";

        public List<Expense> LoadExpenses()
        {
            List<Expense> list = new List<Expense>();

            if (!File.Exists(ExpenseFile))
                return list;

            foreach (string line in File.ReadAllLines(ExpenseFile))
            {
                string[] parts = line.Split('|');

                if (parts.Length == 5)
                {
                    int id;
                    decimal amount;
                    DateTime date;

                    bool validId = int.TryParse(parts[0], out id);

                    bool validAmount = decimal.TryParse(
                        parts[3], NumberStyles.Number,
                        CultureInfo.InvariantCulture, out amount);

                    bool validDate = DateTime.TryParseExact(
                        parts[4], "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out date);

                    if (validId && validAmount && validDate)
                    {
                        list.Add(new Expense
                        {
                            Id = id,
                            Title = parts[1],
                            Category = parts[2],
                            Amount = amount,
                            Date = date
                        });
                    }
                }
            }

            return list;
        }

        public void SaveExpenses(List<Expense> expenses)
        {
            using (StreamWriter writer =
                new StreamWriter(ExpenseFile))
            {
                foreach (Expense e in expenses)
                {
                    writer.WriteLine(
                        e.Id + "|" +
                        e.Title.Replace("|", "/") + "|" +
                        e.Category.Replace("|", "/") + "|" +
                        e.Amount.ToString(
                            CultureInfo.InvariantCulture) + "|" +
                        e.Date.ToString("yyyy-MM-dd"));
                }
            }
        }

        public decimal LoadValue(string file)
        {
            decimal value = 0;

            if (File.Exists(file))
            {
                decimal.TryParse(
                    File.ReadAllText(file),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out value);
            }

            return value;
        }

        public void SaveValue(string file, decimal value)
        {
            File.WriteAllText(
                file,
                value.ToString(CultureInfo.InvariantCulture));
        }

        // Monthly income

        public decimal LoadSalary()
        {
            return LoadValue(SalaryFile);
        }

        public void SaveSalary(decimal salary)
        {
            SaveValue(SalaryFile, salary);
        }

        // Monthly expense budget

        public decimal LoadBudget()
        {
            return LoadValue(BudgetFile);
        }

        public void SaveBudget(decimal budget)
        {
            SaveValue(BudgetFile, budget);
        }

        // Fixed savings

        public decimal LoadGoal()
        {
            return LoadValue(GoalFile);
        }

        public void SaveGoal(decimal savings)
        {
            SaveValue(GoalFile, savings);
        }

        // Export CSV report

        public void ExportCSV(List<Expense> expenses)
        {
            using (StreamWriter writer =
                new StreamWriter("ExpenseReport.csv"))
            {
                writer.WriteLine(
                    "ID,Title,Category,Amount,Date");

                foreach (Expense e in expenses)
                {
                    writer.WriteLine(
                        e.Id + "," +
                        CsvValue(e.Title) + "," +
                        CsvValue(e.Category) + "," +
                        e.Amount.ToString(
                            CultureInfo.InvariantCulture) + "," +
                        e.Date.ToString("yyyy-MM-dd"));
                }
            }
        }

        private string CsvValue(string value)
        {
            return "\"" +
                value.Replace("\"", "\"\"") + "\"";
        }
    }
}