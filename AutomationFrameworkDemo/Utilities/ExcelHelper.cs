using System;
using System.Collections.Generic;
using OfficeOpenXml;
using System.Collections.Generic;
using System.IO;

namespace AutomationFrameworkDemo.Utilities
{
    public class ExcelHelper
    {
        public static List<Dictionary<string, string>> ReadExcel(
            string fileName, string sheetName)
        {
            var dataList = new List<Dictionary<string, string>>();

            string filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "TestData",
                fileName);

            using var package = new ExcelPackage(new FileInfo(filePath));
            var sheet = package.Workbook.Worksheets[sheetName];

            if (sheet == null)
            {
                throw new Exception(
                    $"Excel sheet '{sheetName}' not found in {fileName}");
            }

            int rowCount = sheet.Dimension.Rows;
            int colCount = sheet.Dimension.Columns;

            for (int row = 2; row <= rowCount; row++)
            {
                var rowData = new Dictionary<string, string>();

                for (int col = 1; col <= colCount; col++)
                {
                    string header = sheet.Cells[1, col].Text;
                    string value = sheet.Cells[row, col].Text;

                    rowData[header] = value;
                }

                dataList.Add(rowData);
            }

            return dataList;
        }
    }

}
