using System.Text;

string dataFolder = "Data";

if (!Directory.Exists(dataFolder))
{
    Console.WriteLine("Data folder not found.");
    return;
}

Dictionary<string, decimal> fileSales = new();
decimal totalSales = 0;

foreach (string file in Directory.GetFiles(dataFolder, "*.txt"))
{
    decimal fileTotal = 0;

    foreach (string line in File.ReadAllLines(file))
    {
        if (decimal.TryParse(line, out decimal sale))
        {
            fileTotal += sale;
        }
    }

    fileSales[Path.GetFileName(file)] = fileTotal;
    totalSales += fileTotal;
}

Console.WriteLine($"Total Sales: {totalSales:C}");

GenerateSalesSummary(fileSales, totalSales);

static void GenerateSalesSummary(
    Dictionary<string, decimal> fileSales,
    decimal totalSales)
{
    StringBuilder report = new StringBuilder();

    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine($"Total Sales: {totalSales:C}");
    report.AppendLine();
    report.AppendLine("Details:");

    foreach (var file in fileSales)
    {
        report.AppendLine($"{file.Key}: {file.Value:C}");
    }

    File.WriteAllText("SalesSummary.txt", report.ToString());

    Console.WriteLine("SalesSummary.txt created successfully.");
}