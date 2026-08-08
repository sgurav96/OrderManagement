using System.Linq;
using OrderManagement.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace OrderManagement.Tests
{
    [TestClass]
    public class CsvReaderTests
    {
        [TestMethod]
        public void ReadCsv_WithTempFilePath_ReadsRecords()
        {
            // Arrange: create a temporary CSV file to "mock" the path
            var tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.csv");
            try
            {
                File.WriteAllText(tempPath,
                    "OrderId,Product,Quantity\n" +
                    "1,Widget,3\n" +
                    "2,Gadget,5\n");

                var reader = new CsvReader(); // replace/construct as appropriate

                // Act
                var records = reader.ReadCsv(tempPath);

                // Assert
                Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsNotNull(records);
                Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreNotEqual(0, records.Count());
            }
            finally
            {
                // Cleanup
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
        }

        [TestMethod]
        public void ReadCsv_UsingOutputDirectoryFile_ReadsRecords()
        {
            // Alternative: use a file copied to test output (set "Copy to Output Directory" = "Always")
            // This shows resolving a relative file name to a full path in tests.
            var relativeName = "order1.csv";
            var fullPath = Path.Combine(AppContext.BaseDirectory, relativeName);

            // If the file doesn't exist in output, create it for the test:
            if (!File.Exists(fullPath))
            {
                File.WriteAllText(fullPath,
                    "OrderId,Product,Quantity\n" +
                    "10,Thing,1\n");
            }

            var reader = new CsvReader(); // replace/construct as appropriate
            var records = reader.ReadCsv(fullPath);

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsNotNull(records);
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreNotEqual(0, records.Count());

            // optional cleanup if you created the file
            // File.Delete(fullPath);
        }
    }
}
