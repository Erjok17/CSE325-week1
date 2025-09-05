using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Linq;

namespace FileOperations;

class Program
{
    static void Main(string[] args)
    {
        // Create sample sales files
        CreateSampleSalesFiles();
        
        // Generate sales summary report
        GenerateSalesSummaryReport("./sales", "./sales-summary.txt");
        
        Console.WriteLine("File operations completed. Check sales-summary.txt for results.");
    }

    static void CreateSampleSalesFiles()
    {
        // Create sales directory if it doesn't exist
        if (!Directory.Exists("./sales"))
            Directory.CreateDirectory("./sales");
        
        // Create sample sales files
        File.WriteAllText("./sales/sales-jan.txt", "123456.78");
        File.WriteAllText("./sales/sales-feb.txt", "234567.89");
        File.WriteAllText("./sales/sales-mar.txt", "345678.90");
        File.WriteAllText("./sales/sales-apr.txt", "530864.32");
    }

    public static void GenerateSalesSummaryReport(string directoryPath, string outputFilePath)
    {
        try
        {
            // Get all sales files
            var salesFiles = Directory.GetFiles(directoryPath, "sales*.txt");
            
            decimal totalSales = 0;
            var salesDetails = new List<(string FileName, decimal Amount)>();
            var sb = new StringBuilder();
            
            // Process each sales file
            foreach (var file in salesFiles)
            {
                var content = File.ReadAllText(file);
                if (decimal.TryParse(content.Trim(), out decimal salesAmount))
                {
                    totalSales += salesAmount;
                    salesDetails.Add((Path.GetFileName(file), salesAmount));
                }
            }
            
            // Build the report
            sb.AppendLine("Sales Summary");
            sb.AppendLine("----------------------------");
            sb.AppendLine($" Total Sales: {totalSales.ToString("C")}");
            sb.AppendLine();
            sb.AppendLine(" Details:");
            
            foreach (var detail in salesDetails.OrderBy(d => d.FileName))
            {
                sb.AppendLine($"  {detail.FileName}: {detail.Amount.ToString("C")}");
            }
            
            // Write the report to file
            File.WriteAllText(outputFilePath, sb.ToString());
            
            Console.WriteLine($"Sales summary report generated: {outputFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating sales report: {ex.Message}");
        }
    }
}
