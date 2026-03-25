using ExpenseTracker.Models;
using ExpenseTracker.Storage;

namespace ExpenseTracker.Services
{
    public class ExpenseService
    {
        private readonly JsonStorage _storage;

        public ExpenseService(JsonStorage storage)
        {
            _storage = storage;
        }

        public void AddExpense(string description, decimal amount, string category)
        {
            List<Expense> expenses = _storage.Load();
            int newId = expenses.Count == 0 ? 1 : expenses.Max(e => e.Id) + 1;

            expenses.Add(new Expense
            {
                Id = newId,
                Description = description,
                Amount = amount,
                Date = DateTime.Now,
                Category = category
            });
            _storage.Save(expenses);
            Console.WriteLine("Expense added successfully. newId: " + newId);
        }

        public void UpdateExpense(int id, string? description, decimal? amount, string? category)
        {
            List<Expense> expenses = _storage.Load();
           
           Expense? expense =  expenses.FirstOrDefault(e => e.Id == id);
            if(expense == null)
            {
                Console.WriteLine("Expense not found.");
                return;
            }

            if(description != null)
            {
                expense.Description = description;
            }
            if(amount != null)            {
                expense.Amount = amount.Value;
            }
            if(category != null)
            {
                expense.Category = category;
            }
            _storage.Save(expenses);
             Console.WriteLine("Expense updated successfully.");
        }
        public void DeleteExpense(int id)
        {
           List<Expense> expenses = _storage.Load();

           Expense? expense = expenses.FirstOrDefault(e => e.Id == id);
            if(expense == null)
            {
                Console.WriteLine("Expense not found.");
                return;
            }
            expenses.Remove(expense);
            _storage.Save(expenses);
             Console.WriteLine("Expense deleted successfully.");
        }

        public void ListExpenses()
        {
            List<Expense> expenses = _storage.Load();
            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found.");
                return;
            }

            foreach (var expense in expenses)
            {
                Console.WriteLine($"ID: {expense.Id}, Description: {expense.Description}, Amount: {expense.Amount}, Date: {expense.Date}, Category: {expense.Category}");
            }
        }

        public void Summary(int? month = null)
        {
            List<Expense> expenses = _storage.Load();
            if(month != null)
            {
                expenses = expenses.Where(e => e.Date.Month == month).ToList();
                string monthName = new DateTime(DateTime.Now.Year, month.Value , 1).ToString("MMMM");
                Console.WriteLine($"Summary for {monthName}:");
            }
            else
            {
                Console.WriteLine("Summary for all expenses:");
            }
        }
    }
}