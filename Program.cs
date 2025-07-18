using System;
using System.Globalization;
using System.IO;
using CsvHelper;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the path to the CSV file:");
        string filePath = Console.ReadLine();

        if (!File.Exists(filePath))
        {
            Console.WriteLine("File not found. Exiting...");
            return;
        }

        Console.WriteLine("Enter the output folder path:");
        string outputFolder = Console.ReadLine();

        if (!Directory.Exists(outputFolder))
        {
            Console.WriteLine("Output folder does not exist. Creating it...");
            Directory.CreateDirectory(outputFolder);
        }

        const int RowsPerFile = 1500;
        int fileCounter = 1;
        int rowCounter = 0;

        try
        {
            using (var reader = new StreamReader(filePath))
            {
                string? headerLine = reader.ReadLine(); // Read the header
                if (headerLine == null)
                {
                    Console.WriteLine("The file is empty. Exiting...");
                    return;
                }

                var currentFileWriter = CreateNewFile(outputFolder, fileCounter++, headerLine);

                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (rowCounter >= RowsPerFile)
                    {
                        currentFileWriter.Close();
                        rowCounter = 0;
                        currentFileWriter = CreateNewFile(outputFolder, fileCounter++, headerLine);
                    }

                    currentFileWriter.WriteLine(line);
                    rowCounter++;
                }

                currentFileWriter.Close();
            }

            Console.WriteLine("CSV split completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    static StreamWriter CreateNewFile(string outputFolder, int fileIndex, string headerLine)
    {
        string newFilePath = Path.Combine(outputFolder, $"SplitFile_{fileIndex}.csv");
        var writer = new StreamWriter(newFilePath, false, new System.Text.UTF8Encoding(true));
        writer.WriteLine(headerLine); 
        return writer;
    }
}
