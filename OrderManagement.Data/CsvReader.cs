using CsvHelper;
using CsvHelper.Configuration;
using OrderManagement.Data.Entities;
using System.Globalization;
using System.Linq; // added for ToList()

namespace OrderManagement.Data;

public class CsvReader
{
    public IEnumerable<OrderLineRaw> ReadCsv(string filePath)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = "|",
            HasHeaderRecord = true
        };

        using var reader = new StreamReader(filePath);
        using var csv = new CsvHelper.CsvReader(reader, config); // fully qualified to avoid name collision
        return csv.GetRecords<OrderLineRaw>().ToList();
    }
}
