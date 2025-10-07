using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

class ValidationException : Exception
{
    public ValidationException(string msg) : base(msg) { }
}

enum Category { Food, Transport, Fun, School, Other }

class Income
{
    public DateTime Date { get; set; }
    public string Source { get; set; }
    public decimal Amount { get; set; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Source)) throw new ValidationException("Ienākuma avots nevar būt tukšs.");
        if (Amount <= 0) throw new ValidationException("Ienākuma summa jābūt > 0.");
    }
}

class Expense
{
    public DateTime Date { get; set; }
    public Category Category { get; set; }
    public decimal Amount { get; set; }
    public string Note { get; set; }

    public void Validate()
    {
        if (Amount <= 0) throw new ValidationException("Izdevuma summa jābūt > 0.");
        if (string.IsNullOrWhiteSpace(Note)) Note = "";
    }
}

class Subscription
{
    public string Name { get; set; }
    public decimal MonthlyPrice { get; set; }
    public DateTime StartDate { get; set; }
    public bool IsActive { get; set; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name)) throw new ValidationException("Abonementa nosaukums nevar būt tukšs.");
        if (MonthlyPrice <= 0) throw new ValidationException("Abonementa cena jābūt > 0.");
    }
}

static class Tools
{
    public static decimal SafeParseDecimal(string input)
    {
        if (!decimal.TryParse(input, out var val)) throw new ValidationException("Nepareiza skaitļa ievade.");
        return val;
    }
    public static DateTime SafeParseDate(string input)
    {
        if (!DateTime.TryParse(input, out var d)) throw new ValidationException("Nepareizs datums.");
        return d;
    }
    public static string ReadNonEmptyString(string prompt)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(s)) throw new ValidationException("Teksts nevar būt tukšs.");
        return s.Trim();
    }
    public static decimal SafeDivide(decimal a, decimal b)
    {
        if (b == 0) return 0;
        return a / b;
    }
    public static string Percent(decimal part, decimal whole)
    {
        if (whole == 0) return "0%";
        var p = SafeDivide(part, whole) * 100;
        return Math.Round(p, 1) + "%";
    }
}

class DataStore
{
    public List<Income> Incomes { get; set; } = new List<Income>();
    public List<Expense> Expenses { get; set; } = new List<Expense>();
    public List<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}

class Program
{
    static DataStore store = new DataStore();
    static void Main()
    {
        while (true)
        {
            try
            {
                ShowMainMenu();
                var choice = Console.ReadLine();
                Console.WriteLine();
                switch (choice)
                {
                    case "1": ManageIncomes(); break;
                    case "2": ManageExpenses(); break;
                    case "3": ManageSubscriptions(); break;
                    case "4": ShowAllLists(); break;
                    case "5": FiltersMenu(); break;
                    case "6": Console.WriteLine("Nav papildus opcijas."); break;
                    case "7": MonthReport(); break;
                    case "8": ImportExportMenu(); break;
                    case "0": return;
                    default: Console.WriteLine("Nezināma izvēle."); break;
                }
            }
            catch (ValidationException vex)
            {
                Console.WriteLine("Validācijas kļūda: " + vex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kļūda: " + ex.Message);
            }
            Console.WriteLine("\nNospied Enter, lai turpinātu...");
            Console.ReadLine();
            Console.Clear();
        }
    }

    static void ShowMainMenu()
    {
        Console.WriteLine("=== PERSONĪGAIS FINANŠU PLĀNOTĀJS ===");
        Console.WriteLine("1) Ienākumi");
        Console.WriteLine("2) Izdevumi");
        Console.WriteLine("3) Abonementi");
        Console.WriteLine("4) Saraksti (visi ieraksti)");
        Console.WriteLine("5) Filtri");
        Console.WriteLine("7) Mēneša pārskats (YYYY-MM)");
        Console.WriteLine("8) Import/Export JSON");
        Console.WriteLine("0) Iziet");
        Console.Write("Izvēle: ");
    }

    static void ManageIncomes()
    {
        Console.WriteLine("--- IENĀKUMI ---");
        Console.WriteLine("1) Pievienot");
        Console.WriteLine("2) Rādīt");
        Console.WriteLine("3) Dzēst pēc indeksa");
        Console.Write("Izvēle: ");
        var c = Console.ReadLine();
        if (c == "1")
        {
            AddIncome();
        }
        else if (c == "2")
        {
            PrintIncomes(store.Incomes);
        }
        else if (c == "3")
        {
            PrintIncomes(store.Incomes);
            Console.Write("Indekss dzēšanai: ");
            if (int.TryParse(Console.ReadLine(), out var idx) && idx >= 0 && idx < store.Incomes.Count)
            {
                store.Incomes.RemoveAt(idx);
                Console.WriteLine("Ieraksts dzēsts.");
            }
            else Console.WriteLine("Nederīgs indekss.");
        }
    }
    static void AddIncome()
    {
        Console.WriteLine("Jaunu ienākumu pievienošana:");
        Console.Write("Datums (YYYY-MM-DD): ");
        var date = Tools.SafeParseDate(Console.ReadLine());
        var source = Tools.ReadNonEmptyString("Avots: ");
        Console.Write("Summa (€): ");
        var amount = Tools.SafeParseDecimal(Console.ReadLine());
        var inc = new Income { Date = date, Source = source, Amount = amount };
        inc.Validate();
        store.Incomes.Add(inc);
        Console.WriteLine("Ienākums pievienots.");
    }
    static void PrintIncomes(List<Income> list)
    {
        Console.WriteLine("Index | Date       | Source                 | Amount");
        Console.WriteLine("---------------------------------------------------");
        for (int i = 0; i < list.Count; i++)
        {
            var it = list[i];
            Console.WriteLine($"{i,5} | {it.Date:yyyy-MM-dd} | {it.Source.PadRight(20).Substring(0, Math.Min(20, it.Source.Length))} | {it.Amount} €");
        }
    }

    static void ManageExpenses()
    {
        Console.WriteLine("--- IZDEVUMI ---");
        Console.WriteLine("1) Pievienot");
        Console.WriteLine("2) Rādīt");
        Console.WriteLine("3) Dzēst pēc indeksa");
        Console.Write("Izvēle: ");
        var c = Console.ReadLine();
        if (c == "1") AddExpense();
        else if (c == "2") PrintExpenses(store.Expenses);
        else if (c == "3")
        {
            PrintExpenses(store.Expenses);
            Console.Write("Indekss dzēšanai: ");
            if (int.TryParse(Console.ReadLine(), out var idx) && idx >= 0 && idx < store.Expenses.Count)
            {
                store.Expenses.RemoveAt(idx);
                Console.WriteLine("Ieraksts dzēsts.");
            }
            else Console.WriteLine("Nederīgs indekss.");
        }
    }
    static void AddExpense()
    {
        Console.WriteLine("Jaunu izdevumu pievienošana:");
        Console.Write("Datums (YYYY-MM-DD): ");
        var date = Tools.SafeParseDate(Console.ReadLine());
        Console.WriteLine("Kategorija: 0-Food 1-Transport 2-Fun 3-School 4-Other");
        Console.Write("Izvēle: ");
        if (!int.TryParse(Console.ReadLine(), out var catInt) || catInt < 0 || catInt > 4) throw new ValidationException("Nederīga kategorija.");
        var cat = (Category)catInt;
        Console.Write("Summa (€): ");
        var amount = Tools.SafeParseDecimal(Console.ReadLine());
        Console.Write("Piezīme: ");
        var note = Console.ReadLine() ?? "";
        var exp = new Expense { Date = date, Category = cat, Amount = amount, Note = note };
        exp.Validate();
        store.Expenses.Add(exp);
        Console.WriteLine("Izdevums pievienots.");
    }
    static void PrintExpenses(List<Expense> list)
    {
        Console.WriteLine("Index | Date       | Category  | Amount    | Note");
        Console.WriteLine("---------------------------------------------------");
        for (int i = 0; i < list.Count; i++)
        {
            var it = list[i];
            Console.WriteLine($"{i,5} | {it.Date:yyyy-MM-dd} | {it.Category.ToString().PadRight(9)} | {it.Amount,8} € | {it.Note}");
        }
    }

    static void ManageSubscriptions()
    {
        Console.WriteLine("--- ABONEMENTI ---");
        Console.WriteLine("1) Pievienot");
        Console.WriteLine("2) Rādīt");
        Console.WriteLine("3) Aktivizēt/Deaktivizēt pēc indeksa");
        Console.WriteLine("4) Dzēst pēc indeksa");
        Console.Write("Izvēle: ");
        var c = Console.ReadLine();
        if (c == "1") AddSubscription();
        else if (c == "2") PrintSubscriptions();
        else if (c == "3")
        {
            PrintSubscriptions();
            Console.Write("Indekss: ");
            if (int.TryParse(Console.ReadLine(), out var idx) && idx >= 0 && idx < store.Subscriptions.Count)
            {
                store.Subscriptions[idx].IsActive = !store.Subscriptions[idx].IsActive;
                Console.WriteLine("Statuss mainīts.");
            }
            else Console.WriteLine("Nederīgs indekss.");
        }
        else if (c == "4")
        {
            PrintSubscriptions();
            Console.Write("Indekss dzēšanai: ");
            if (int.TryParse(Console.ReadLine(), out var idx) && idx >= 0 && idx < store.Subscriptions.Count)
            {
                store.Subscriptions.RemoveAt(idx);
                Console.WriteLine("Dzēsts.");
            }
            else Console.WriteLine("Nederīgs indekss.");
        }
    }
    static void AddSubscription()
    {
        Console.WriteLine("Jauns abonements:");
        var name = Tools.ReadNonEmptyString("Nosaukums: ");
        Console.Write("Mēneša cena (€): ");
        var price = Tools.SafeParseDecimal(Console.ReadLine());
        Console.Write("Sākuma datums (YYYY-MM-DD): ");
        var start = Tools.SafeParseDate(Console.ReadLine());
        var sub = new Subscription { Name = name, MonthlyPrice = price, StartDate = start, IsActive = true };
        sub.Validate();
        store.Subscriptions.Add(sub);
        Console.WriteLine("Abonements pievienots.");
    }
    static void PrintSubscriptions()
    {
        Console.WriteLine("Index | Name                   | Price (€) | StartDate   | Active");
        Console.WriteLine("---------------------------------------------------------------");
        for (int i = 0; i < store.Subscriptions.Count; i++)
        {
            var s = store.Subscriptions[i];
            Console.WriteLine($"{i,5} | {s.Name.PadRight(22).Substring(0, Math.Min(22, s.Name.Length))} | {s.MonthlyPrice,8} | {s.StartDate:yyyy-MM-dd} | {(s.IsActive ? "Yes" : "No")}");
        }
    }

    static void ShowAllLists()
    {
        Console.WriteLine("=== VISI IERAKSTI SAKĀRTOTI PĒC DATUMA (DILSTOŠI) ===");
        var all = new List<(DateTime dt, string text)>();
        foreach (var i in store.Incomes) all.Add((i.Date, $"INCOME: {i.Source} +{i.Amount} €"));
        foreach (var e in store.Expenses) all.Add((e.Date, $"EXPENSE: {e.Category} -{e.Amount} € ({e.Note})"));
        foreach (var s in store.Subscriptions) all.Add((s.StartDate, $"SUBS: {s.Name} {s.MonthlyPrice}€ {(s.IsActive ? "active" : "inactive")}"));
        foreach (var item in all.OrderByDescending(x => x.dt))
        {
            Console.WriteLine($"{item.dt:yyyy-MM-dd} | {item.text}");
        }
    }

    static void FiltersMenu()
    {
        Console.WriteLine("--- FILTRI ---");
        Console.WriteLine("1) Pēc datuma diapazona (izdevumi)");
        Console.WriteLine("2) Pēc kategorijas (izdevumi)");
        Console.Write("Izvēle: ");
        var c = Console.ReadLine();
        if (c == "1")
        {
            Console.Write("Sākuma datums (YYYY-MM-DD): ");
            var d1 = Tools.SafeParseDate(Console.ReadLine());
            Console.Write("Beigu datums (YYYY-MM-DD): ");
            var d2 = Tools.SafeParseDate(Console.ReadLine());
            var sel = store.Expenses.Where(e => e.Date.Date >= d1.Date && e.Date.Date <= d2.Date).ToList();
            PrintExpenses(sel);
            Console.WriteLine($"Kopā: {sel.Sum(x => x.Amount)} €");
        }
        else if (c == "2")
        {
            Console.WriteLine("Kategorija: 0-Food 1-Transport 2-Fun 3-School 4-Other");
            if (!int.TryParse(Console.ReadLine(), out var k) || k < 0 || k > 4) throw new ValidationException("Nederīga kategorija.");
            var cat = (Category)k;
            var sel = store.Expenses.Where(e => e.Category == cat).ToList();
            PrintExpenses(sel);
            Console.WriteLine($"Kopā: {sel.Sum(x => x.Amount)} €");
        }
    }

    static void MonthReport()
    {
        Console.Write("Ievadi mēnesi formātā YYYY-MM: ");
        var s = Console.ReadLine();
        if (!DateTime.TryParse(s + "-01", out var monthStart)) { Console.WriteLine("Nederīgs formāts."); return; }
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);
        var incomes = store.Incomes.Where(i => i.Date.Date >= monthStart.Date && i.Date.Date <= monthEnd.Date).ToList();
        var expenses = store.Expenses.Where(e => e.Date.Date >= monthStart.Date && e.Date.Date <= monthEnd.Date).ToList();
        var activeSubs = store.Subscriptions.Where(su => su.IsActive && su.StartDate.Date <= monthEnd.Date).ToList();
        decimal incomeSum = incomes.Sum(i => i.Amount);
        decimal expenseSum = expenses.Sum(e => e.Amount);
        decimal subsSum = activeSubs.Sum(su => su.MonthlyPrice);
        Console.WriteLine($"Mēneša pārskats: {monthStart:yyyy-MM}");
        Console.WriteLine($"Ienākumi: {incomeSum} €");
        Console.WriteLine($"Izdevumi: {expenseSum} €");
        Console.WriteLine($"Aktīvo abonementu summa: {subsSum} €");
        Console.WriteLine($"NETO: {incomeSum - expenseSum - subsSum} €");
        Console.WriteLine("\nKategoriju sadalījums:");
        var categories = Enum.GetValues(typeof(Category)).Cast<Category>();
        foreach (var cat in categories)
        {
            var ssum = expenses.Where(e => e.Category == cat).Sum(e => e.Amount);
            Console.WriteLine($"{cat}: {ssum} € ({Tools.Percent(ssum, expenseSum)})");
        }
        var biggest = expenses.OrderByDescending(e => e.Amount).FirstOrDefault();
        if (biggest != null) Console.WriteLine($"\nLielākais izdevums: {biggest.Amount} € ({biggest.Category}) piezīme: {biggest.Note}");
        else Console.WriteLine("\nNav izdevumu šajā mēnesī.");
        int days = (monthEnd - monthStart).Days + 1;
        decimal avgPerDay = Tools.SafeDivide(expenseSum, days);
        Console.WriteLine($"Vidējais dienas tēriņš: {Math.Round(avgPerDay, 2)} €");
    }

    static void ImportExportMenu()
    {
        Console.WriteLine("--- IMPORT / EXPORT JSON ---");
        Console.WriteLine("1) Eksportēt (izvadīt JSON konsolē)");
        Console.WriteLine("2) Importēt (ielīmēt JSON konsolē)");
        Console.Write("Izvēle: ");
        var c = Console.ReadLine();
        if (c == "1")
        {
            var json = JsonSerializer.Serialize(store, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine("=== JSON START ===");
            Console.WriteLine(json);
            Console.WriteLine("=== JSON END ===");
        }
        else if (c == "2")
        {
            Console.WriteLine("Ielīmē JSON vienā rindā vai vairākās rindās. Pabeidz ar tukšu rindu.");
            string line; string input = "";
            while ((line = Console.ReadLine()) != null)
            {
                if (line == "") break;
                input += line + "\n";
            }
            try
            {
                var tmp = JsonSerializer.Deserialize<DataStore>(input);
                if (tmp == null) throw new ValidationException("Nav pareizs JSON.");
                foreach (var inc in tmp.Incomes) inc.Validate();
                foreach (var exp in tmp.Expenses) exp.Validate();
                foreach (var sub in tmp.Subscriptions) sub.Validate();
                store = tmp;
                Console.WriteLine("Importēts veiksmīgi.");
            }
            catch (ValidationException ve) { Console.WriteLine("Validācijas kļūda importā: " + ve.Message); }
            catch (Exception ex) { Console.WriteLine("Importa kļūda: " + ex.Message); }
        }
    }
} 
