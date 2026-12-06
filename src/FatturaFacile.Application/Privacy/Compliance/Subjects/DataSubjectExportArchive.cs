// <copyright file="DataSubjectExportArchive.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json;

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// Packs the dossier of a data subject in a zip archive with the JSON export and one CSV file per table (Laravel
/// "SubjectDataExporter").
/// </summary>
public static class DataSubjectExportArchive
{
    /// <summary>
    /// The media type of the archive.
    /// </summary>
    public const string ContentType = "application/zip";

    private const string FormulaPrefixes = "=+-@\t\r";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>
    /// Creates the archive.
    /// </summary>
    /// <param name="dossier">The dossier.</param>
    /// <returns>The bytes of the zip file.</returns>
    public static byte[] Create(SubjectDossierDto dossier)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            AddEntry(archive, "export.json", JsonSerializer.Serialize(dossier, JsonOptions));
            var person = dossier.PersonalData;
            AddEntry(
                archive,
                "contacts.csv",
                Csv(
                    ["id", "company_name", "first_name", "last_name", "email", "phone", "vat_number", "fiscal_code", "uid_number", "iban"],
                    [[dossier.SubjectId.ToString(), person.CompanyName, person.FirstName, person.LastName, person.Email, person.Phone, person.VatNumber, person.FiscalCode, person.UidNumber, person.Iban]]));
            AddEntry(
                archive,
                "contact_addresses.csv",
                Csv(
                    ["id", "type", "street", "house_number", "postal_code", "city", "state_canton", "country"],
                    [.. person.Addresses.Select(a => (IReadOnlyList<string?>)[a.Id.ToString(), a.Type, a.Street, a.HouseNumber, a.PostalCode, a.City, a.StateCanton, a.Country])]));
            AddEntry(
                archive,
                "invoices.csv",
                Csv(
                    ["id", "invoice_number", "date", "due_date", "total_net", "total_tax", "total_gross", "currency", "payment_status"],
                    [.. dossier.CommercialRecords.Invoices.Select(i => (IReadOnlyList<string?>)[i.Id.ToString(), i.InvoiceNumber, Date(i.Date), i.DueDate is { } due ? Date(due) : null, Number(i.TotalNet), Number(i.TotalTax), Number(i.TotalGross), i.Currency, i.PaymentStatus])]));
        }

        return stream.ToArray();
    }

    private static string Date(DateOnly value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Number(decimal value) => value.ToString(CultureInfo.InvariantCulture);

    private static void AddEntry(ZipArchive archive, string name, string content)
    {
        var entry = archive.CreateEntry(name, CompressionLevel.Optimal);
        using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        writer.Write(content);
    }

    private static string Csv(IReadOnlyList<string> header, IReadOnlyList<IReadOnlyList<string?>> rows)
    {
        var builder = new StringBuilder();
        _ = builder.AppendJoin(',', header).Append('\n');
        foreach (var row in rows)
        {
            _ = builder.AppendJoin(',', row.Select(Cell)).Append('\n');
        }

        return builder.ToString();
    }

    private static string Cell(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var safe = FormulaPrefixes.Contains(value[0], StringComparison.Ordinal) ? "'" + value : value;
        return NeedsQuotes(safe) ? "\"" + safe.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : safe;
    }

    private static bool NeedsQuotes(string value) => value.AsSpan().IndexOfAny(',', '"', '\n') >= 0;
}
