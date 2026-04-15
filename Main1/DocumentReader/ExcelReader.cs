using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace ICD_import_razorPages_core.Services
{
    public class ExcelReader : IFileReader
    {
        string _filePath;
        public ExcelReader(string path)
        {
            _filePath = path;
        }

        public delegate DataTable ReadHandler();

        public DataTable ReadAsync()
        {
            var handler = new ReadHandler(read);

            IAsyncResult resultObj = handler.BeginInvoke(null, null);
            var result = handler.EndInvoke(resultObj);
            return result;
        }

        public DataTable read()
        {
            DataTable dt = new DataTable();
            using (SpreadsheetDocument doc = SpreadsheetDocument.Open(_filePath, false))
            {
                WorkbookPart workbookPart = doc.WorkbookPart;
                Sheet theSheet = workbookPart.Workbook.Descendants<Sheet>().FirstOrDefault();
                if (theSheet == null)
                {
                    throw new ArgumentException("sheetName");
                }

                WorksheetPart wsPart = (WorksheetPart)(workbookPart.GetPartById(theSheet.Id));
                var rows = wsPart.Worksheet.Descendants<Row>();
                var stringTable = workbookPart.GetPartsOfType<SharedStringTablePart>().FirstOrDefault();

                // добавление столбцов в datatable

                //dt.Columns.AddRange(rows[fromRow].Elements<Cell>())

                int j = 0;
                foreach (Row row in rows)
                {                 
                        dt.Rows.Add();
                        int i = 0;
                        foreach (Cell c in row.Elements<Cell>())
                        {
                            if (j == 0)
                                dt.Columns.Add((i).ToString());
                            if (i < dt.Columns.Count)
                                dt.Rows[dt.Rows.Count - 1][i++] = GetCellValue(doc, c);
                        }
                    j++;

                }

            }
            return dt;
        }

        private string GetCellValue(SpreadsheetDocument doc, Cell cell)
        {
            string value = "";
            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                value = doc.WorkbookPart.GetPartsOfType<SharedStringTablePart>().FirstOrDefault().SharedStringTable
        .ElementAt(int.Parse(cell.CellValue.InnerText)).InnerText;
            }
            else if (cell.DataType == null)
            {
                try {
                    return DateTime.FromOADate(Double.Parse(cell.InnerText)).ToShortDateString();
                }
                catch
                {
                    return cell.InnerText;
                }
            }

            return value;
        }
    }
}
