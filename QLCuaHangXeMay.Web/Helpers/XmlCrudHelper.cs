using System.Data;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Web.Helpers;

public static class XmlCrudHelper
{
    private const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZÁÀẢÃẠĂẮẰẲẴẶÂẤẦẨẪẬĐÉÈẺẼẸÊẾỀỂỄỆÍÌỈĨỊÓÒỎÕỌÔỐỒỔỖỘƠỚỜỞỠỢÚÙỦŨỤƯỨỪỬỮỰÝỲỶỸỴ";
    private const string Lower = "abcdefghijklmnopqrstuvwxyzáàảãạăắằẳẵặâấầẩẫậđéèẻẽẹêếềểễệíìỉĩịóòỏõọôốồổỗộơớờởỡợúùủũụưứừửữựýỳỷỹỵ";

    public static string BuildContains(string field, string keyword)
    {
        string lowerKey = keyword.Trim().ToLowerInvariant();
        return $"contains(translate({field}, '{Upper}', '{Lower}'), {XmlDataService.EscapeXPathLiteral(lowerKey)})";
    }

    public static string BuildEquals(string field, string value)
    {
        return $"{field}={XmlDataService.EscapeXPathLiteral(value.Trim())}";
    }

    public static List<string> ValidateRecordAgainstXsd(
        XmlDataService xml,
        string tableName,
        string keyField,
        string keyValue,
        Dictionary<string, string> fields,
        bool isUpdate)
    {
        var errors = new List<string>();
        string xsdPath = XmlPaths.GetXsdPath(tableName);
        if (!File.Exists(xsdPath))
        {
            errors.Add($"Không tìm thấy lược đồ XSD tại: {xsdPath}");
            return errors;
        }

        try
        {
            var doc = (XmlDocument)xml.LoadDocument(tableName).CloneNode(true);
            XmlElement root = doc.DocumentElement ?? (XmlElement)doc.AppendChild(doc.CreateElement("NewDataSet"))!;

            XmlElement newRow = doc.CreateElement(tableName);
            foreach (var kv in fields)
            {
                XmlElement cell = doc.CreateElement(kv.Key);
                cell.InnerText = kv.Value ?? string.Empty;
                newRow.AppendChild(cell);
            }

            if (isUpdate)
            {
                XmlNode? oldNode = doc.SelectSingleNode($"/NewDataSet/{tableName}[{keyField}={XmlDataService.EscapeXPathLiteral(keyValue)}]");
                if (oldNode != null)
                {
                    root.ReplaceChild(newRow, oldNode);
                }
                else
                {
                    root.AppendChild(newRow);
                }
            }
            else
            {
                root.AppendChild(newRow);
            }

            var schemas = new XmlSchemaSet();
            schemas.Add(null, xsdPath);
            schemas.Compile();

            var settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                Schemas = schemas,
                ValidationFlags = XmlSchemaValidationFlags.ReportValidationWarnings
            };

            settings.ValidationEventHandler += (_, e) =>
            {
                string severity = e.Severity == XmlSeverityType.Warning ? "Cảnh báo" : "Lỗi XSD";
                int line = e.Exception?.LineNumber ?? 0;
                int col = e.Exception?.LinePosition ?? 0;
                errors.Add($"[{severity}] (Dòng {line}, Cột {col}): {e.Message}");
            };

            using var nodeReader = new XmlNodeReader(doc);
            using var reader = XmlReader.Create(nodeReader, settings);
            while (reader.Read()) { }
        }
        catch (XmlException xex)
        {
            errors.Add($"[Lỗi cú pháp XML] (Dòng {xex.LineNumber}, Cột {xex.LinePosition}): {xex.Message}");
        }
        catch (Exception ex)
        {
            errors.Add($"[Lỗi kiểm tra XSD]: {ex.Message}");
        }

        return errors;
    }

    public static string CellText(DataRow row, string col) =>
        row.Table.Columns.Contains(col) ? row[col]?.ToString()?.Trim() ?? string.Empty : string.Empty;

    public static int CellInt(DataRow row, string col) =>
        int.TryParse(CellText(row, col), NumberStyles.Any, CultureInfo.InvariantCulture, out int v) ? v : 0;

    public static decimal CellDecimal(DataRow row, string col) =>
        decimal.TryParse(CellText(row, col), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal v) ? v : 0m;
}
