// <copyright file="LsvBddFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.Files;

/// <summary>The LSV+ and PostFinance BDD file of 160 character records and its rejections.</summary>
public static class LsvBddFile
{
    private const int Length = 160;

    /// <summary>Writes the file.</summary>
    /// <param name="context">The creditor side.</param>
    /// <param name="lines">The receivables.</param>
    /// <returns>The file.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The data does not allow the operation.</exception>
    public static string Build(RemittanceContext context, IReadOnlyList<RemittanceLine> lines)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(lines);
        var header = FixedRecord.Blank(Length);
        FixedRecord.Put(header, 1, 1, "H");
        FixedRecord.Put(header, 2, 3, string.Equals(context.BatchType, CollectionBatchTypes.Bdd, StringComparison.Ordinal) ? "BDD" : "LSV");
        FixedRecord.Put(header, 5, 10, (context.CreditorIdentifier ?? string.Empty).ToUpperInvariant());
        FixedRecord.Put(header, 15, 8, context.RemittanceDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
        FixedRecord.Put(header, 23, 6, context.BatchNumber.ToString("000000", CultureInfo.InvariantCulture));
        FixedRecord.Put(header, 29, 3, context.Currency);
        FixedRecord.Put(header, 32, 21, context.CreditorIban);
        FixedRecord.Put(header, 53, 30, FixedRecord.Ascii(context.CreditorName));
        FixedRecord.Put(header, 83, 8, context.ExecutionDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
        List<string> records = [new string(header)];
        var sequence = 0;
        foreach (var line in lines)
        {
            sequence++;
            if (!QrrReference.IsValid(line.QrrReference))
            {
                throw CollectionErrors.InvalidFileData("qrr_reference", line.InvoiceNumber);
            }

            if (!IbanValidator.IsValid(line.DebtorIban) || !CollectionIdentifiers.HasSwissClearing(line.DebtorIban))
            {
                throw CollectionErrors.InvalidFileData("debtor_iban", line.InvoiceNumber);
            }

            var record = FixedRecord.Blank(Length);
            FixedRecord.Put(record, 1, 1, "T");
            FixedRecord.Put(record, 2, 6, sequence.ToString("000000", CultureInfo.InvariantCulture));
            FixedRecord.Put(record, 8, 27, line.QrrReference!);
            FixedRecord.Put(record, 35, 34, line.DebtorIban);
            FixedRecord.Put(record, 69, 30, FixedRecord.Ascii(line.DebtorName));
            FixedRecord.Put(record, 99, 12, FixedRecord.Cents(line.Amount, 12));
            FixedRecord.Put(record, 111, 8, line.DueDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
            FixedRecord.Put(record, 119, 35, line.EndToEndId);
            records.Add(new string(record));
        }

        var footer = FixedRecord.Blank(Length);
        FixedRecord.Put(footer, 1, 1, "Z");
        FixedRecord.Put(footer, 2, 6, sequence.ToString("000000", CultureInfo.InvariantCulture));
        FixedRecord.Put(footer, 8, 18, FixedRecord.Cents(lines.Sum(l => l.Amount), 18));
        records.Add(new string(footer));
        return string.Join("\r\n", records) + "\r\n";
    }

    /// <summary>Reads the rejection records.</summary>
    /// <param name="content">The file.</param>
    /// <returns>The returns.</returns>
    public static IReadOnlyList<ParsedReturn> ParseReturns(string content) =>
    [
        .. FixedRecord.Rows(content).Where(r => r.Length >= 155 && r[0] == 'R').Select(row =>
        {
            _ = long.TryParse(row.AsSpan(98, 12), NumberStyles.Integer, CultureInfo.InvariantCulture, out var cents);
            return new ParsedReturn(row[118..153].Trim(), ReturnReasonCatalog.ToIso(row.Substring(153, 2).Trim(), "LSV"))
            {
                ReasonSource = "LSV",
                ReturnType = "CH_LSV_REJECTION",
                Amount = cents / 100m,
                ReturnDate = DateOnly.TryParseExact(row.AsSpan(110, 8), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null,
            };
        }),
    ];
}
