using System.Text;
using System.Xml;
using System.Xml.Schema;
using QLCuaHangXeMay.Models;

namespace QLCuaHangXeMay.Services;

/// <summary>
/// Kiểm tra tính hợp lệ của tài liệu XML theo lược đồ XSD chuẩn W3C (XmlSchemaSet).
/// Báo rõ tên tệp, số dòng (LineNumber), vị trí cột (LinePosition) khi phát hiện sai kiểu,
/// sai miền giá trị, thiếu thẻ bắt buộc, sai thứ tự thẻ hoặc trùng khóa chính xs:key.
/// </summary>
public class XmlValidatorService
{
    public ValidationResultItem ValidateTable(string tableName)
    {
        string xmlPath = XmlPaths.GetXmlPath(tableName);
        string xsdPath = XmlPaths.GetXsdPath(tableName);
        return ValidateFileAgainstSchema(tableName, xmlPath, xsdPath);
    }

    public ValidationResultItem ValidateFileAgainstSchema(string tableName, string xmlPath, string xsdPath)
    {
        string xmlFileName = Path.GetFileName(xmlPath);
        string xsdFileName = Path.GetFileName(xsdPath);

        var result = new ValidationResultItem
        {
            TableName = tableName,
            XmlFileName = xmlFileName,
            XsdFileName = xsdFileName,
            IsValid = true
        };

        if (!File.Exists(xmlPath))
        {
            result.IsValid = false;
            result.Errors.Add($"[{xmlFileName}] Không tìm thấy tệp XML tại: {xmlPath}");
            return result;
        }

        if (!File.Exists(xsdPath))
        {
            result.IsValid = false;
            result.Errors.Add($"[{xsdFileName}] Không tìm thấy lược đồ XSD tại: {xsdPath}");
            return result;
        }

        try
        {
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
                result.IsValid = false;
                string severity = e.Severity == XmlSeverityType.Warning ? "Cảnh báo" : "Lỗi XSD";
                int line = e.Exception?.LineNumber ?? 0;
                int col = e.Exception?.LinePosition ?? 0;
                result.Errors.Add($"[{severity}] Tệp {xmlFileName} (Dòng {line}, Cột {col}): {e.Message}");
            };

            using var reader = XmlReader.Create(xmlPath, settings);
            while (reader.Read()) { }
        }
        catch (XmlException xex)
        {
            result.IsValid = false;
            result.Errors.Add($"[Lỗi cú pháp XML] Tệp {xmlFileName} (Dòng {xex.LineNumber}, Cột {xex.LinePosition}): {xex.Message}");
        }
        catch (Exception ex)
        {
            result.IsValid = false;
            result.Errors.Add($"[Lỗi hệ thống] Tệp {xmlFileName}: {ex.Message}");
        }

        return result;
    }

    public List<ValidationResultItem> ValidateAllTables()
    {
        var results = new List<ValidationResultItem>();
        foreach (string table in XmlPaths.SyncInsertOrder)
        {
            results.Add(ValidateTable(table));
        }
        return results;
    }

    public (bool AllValid, List<ValidationResultItem> Results, string ErrorReport) ValidateAllWithReport()
    {
        var results = ValidateAllTables();
        var failed = results.Where(r => !r.IsValid).ToList();
        if (failed.Count == 0)
            return (true, results, string.Empty);

        var sb = new StringBuilder();
        sb.AppendLine($"Phát hiện {failed.Count}/{results.Count} bảng XML không hợp lệ theo lược đồ XSD:");
        foreach (var item in failed)
        {
            sb.AppendLine($"• Bảng {item.TableName} ({item.XmlFileName} ↔ {item.XsdFileName}):");
            foreach (string err in item.Errors)
            {
                sb.AppendLine($"   - {err}");
            }
        }
        return (false, results, sb.ToString());
    }
}
