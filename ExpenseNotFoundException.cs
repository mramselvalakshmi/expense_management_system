using System;

namespace miniproject
{
    public class ExpenseNotFoundException : Exception
    {
        public ExpenseNotFoundException(string message)
            : base(message)
        {
        }
    }
}