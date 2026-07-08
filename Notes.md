# W01 Assignment Notes

## Additional Pizza Record

- Id: 4
- Name: BBQ Chicken
- IsGlutenFree: false

## API Test Results

| Method | Status Code |
|---------|-------------|
| GET | 200 OK |
| POST | 201 Created |
| PUT | 204 No Content |
| DELETE | 204 No Content |

## Sales Summary Function

(Below is the `GenerateSalesSummary()` method from my FileProject.)

{Console.WriteLine($"Total Sales: {totalSales:C}");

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
}}