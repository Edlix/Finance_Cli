using System.CommandLine;
using ExpenseTracker.Services;
using ExpenseTracker.Storage; 
using ExpenseTracker.Models;
using System.Runtime.InteropServices;
using System.ComponentModel;
using System.ComponentModel.Design;

string storageFilePath = Path.Combine(Directory.GetCurrentDirectory(), "expenses.json");
JsonStorage storage = new JsonStorage(storageFilePath);
ExpenseService service = new ExpenseService(storage);

// This is for the Add command
var addCommand = new Command("add", "Add a new expense");
var addDescription = new Option<string>("--description", "Description of the expense") { IsRequired = true };
var addAmount = new Option<decimal>("--amount", "Amount of the expense") { IsRequired = true };
var addCategory = new Option<string>("--category", "Category of the expense");

addCommand.AddOption(addDescription);
addCommand.AddOption(addAmount);
addCommand.AddOption(addCategory);
addCommand.SetHandler((Desc, Amount, cat) =>
{
    service.AddExpense(Desc, Amount, cat ?? "General");

}, addDescription, addAmount, addCategory);

// this is for the Update command
  var updateCommand = new Command("update", "Update an existing expense");
  var updateId = new Option<int>("--id", "Expense ID") { IsRequired = true };
  var updateDescription = new Option<string?>("--description", "New description");
  var updateAmount = new Option<decimal?>("--amount", "New amount");
  var updateCategory = new Option<string?>("--category", "New category");

  updateCommand.AddOption(updateId);
  updateCommand.AddOption(updateDescription);
  updateCommand.AddOption(updateAmount);
  updateCommand.AddOption(updateCategory);
  updateCommand.SetHandler((id, desc, amount, cat) =>
  {
      service.UpdateExpense(id, desc, amount, cat);
  }, updateId, updateDescription, updateAmount, updateCategory);

  // this is for the Delete command
  var deleteCommand = new Command("delete", "Delete an expense");
  var deleteId = new Option<int>("--id", "Expense ID") { IsRequired = true };

  deleteCommand.AddOption(deleteId);
  deleteCommand.SetHandler((id) =>
  {
      service.DeleteExpense(id);
  }, deleteId);

  // this is for the List command
  var listCommand = new Command("list", "List all expenses");
  listCommand.SetHandler(() => service.ListExpenses());

  // this is for the Summary command
  var summaryCommand = new Command("summary", "Show expense summary");
  var summaryMonth = new Option<int?>("--month", "Month number (1-12)");

  summaryCommand.AddOption(summaryMonth);
  summaryCommand.SetHandler((month) =>
  {
      service.Summary(month);
  }, summaryMonth);

  // --- Root ---
  var rootCommand = new RootCommand("Expense Tracker CLI");
  rootCommand.AddCommand(addCommand);
  rootCommand.AddCommand(updateCommand);
  rootCommand.AddCommand(deleteCommand);
  rootCommand.AddCommand(listCommand);
  rootCommand.AddCommand(summaryCommand);

  await rootCommand.InvokeAsync(args);
