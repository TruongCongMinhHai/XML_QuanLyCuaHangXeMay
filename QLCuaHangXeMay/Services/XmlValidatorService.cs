using System.Xml;
using System.Xml.Schema;
using QLCuaHangXeMay.Models;

namespace QLCuaHangXeMay.Services;

/// <summary>
/// Kiểm tra tính hợp lệ của tài liệu XML theo lược đồ XSD chuẩn W3C (XmlSchemaSet).
/// </summary>
public class XmlValidatorService
{
    public ValidationResultItem ValidateTable(string tableName)
    {
        var result = new ValidationResultItem { TableName = tableName, IsValid = true };
        string xmlPath = XmlPaths.GetXmlPath(tableName);
        string xsdPath = XmlPaths.GetXsdPath(tableName);

        if (!File.Exists(xmlPath))
        {
            result.IsValid = false;
            result.Errors.Add($"Không tìm thấy file XML: {xmlPath}");
            return result;
        }

        if (!File.Exists(xsdPath))
        {
            result.IsValid = false;
            result.Errors.Add($"Không tìm thấy lược đồ XSD: {xsdPath}");
            return result;
        }

        try
        {
            var schemas = new XmlSchemaSet();
            schemas.Add(null, xsdPath);

            var settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                Schemas = schemas
            };

            settings.ValidationEventHandler += (_, e) =>
            {
                result.IsValid = false;
                string severity = e.Severity == XmlSeverityType.Warning ? "Cảnh báo" : "Lỗi";
                result.Errors.Add($"[{severity}] Dòng {e.Exception?.LineNumber}, Cột {e.Exception?.LinePosition}: {e.Message}");
            };

            using var reader = XmlReader.Create(xmlPath, settings);
            while (reader.Read()) { }
        }
        catch (Exception ex)
        {
            result.IsValid = false;
            result.Errors.Add($"Lỗi cú pháp XML: {ex.Message}");
        }

        return result;
    }

    public List<ValidationResultItem> ValidateAllTables()
    {
        var results = new List<ValidationResultItem>();
        foreach (string table in XmlPaths.AllTables)
        {
            results.Add(ValidateTable(table));
        }
        return results;
    }
}
