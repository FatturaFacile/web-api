// <copyright file="CbiRiBaFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.Files;

/// <summary>The CBI Ri.Ba. flow of 120 character records and its unpaid returns.</summary>
public static class CbiRiBaFile
{
    private const int Length = 120;

    /// <summary>Writes the flow.</summary>
    /// <param name="context">The creditor side.</param>
    /// <param name="lines">The receivables.</param>
    /// <returns>The file.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The data does not allow the operation.</exception>
    public static string Build(RemittanceContext context, IReadOnlyList<RemittanceLine> lines)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(lines);
        var creditor = CollectionIdentifiers.AbiCab(context.CreditorIban);
        var sia = FixedRecord.Digits(context.SiaCode, 5);
        var abi = FixedRecord.Digits(creditor?.Abi, 5);
        var account = FixedRecord.Digits(creditor is null ? null : context.CreditorIban[15..], 12);
        var date = context.RemittanceDate.ToString("ddMMyy", CultureInfo.InvariantCulture);
        var support = string.Create(CultureInfo.InvariantCulture, $"RIBA{context.BatchNumber:000000}{context.RemittanceDate:yyyyMMdd}");
        List<string> records = [Envelope("IB", sia, abi, date, support, static _ => { })];
        var progressive = 0;
        foreach (var line in lines)
        {
            progressive++;
            if (line.DebtorAbi is null || line.DebtorCab is null)
            {
                throw CollectionErrors.MissingBankCoordinates(line.InvoiceNumber);
            }

            var receipt = Record("14", progressive);
            FixedRecord.Put(receipt, 23, 6, line.DueDate.ToString("ddMMyy", CultureInfo.InvariantCulture));
            FixedRecord.Put(receipt, 29, 5, "30000");
            FixedRecord.Put(receipt, 34, 13, FixedRecord.Cents(line.Amount, 13));
            FixedRecord.Put(receipt, 47, 1, "-");
            FixedRecord.Put(receipt, 48, 5, abi);
            FixedRecord.Put(receipt, 53, 5, FixedRecord.Digits(creditor?.Cab, 5));
            FixedRecord.Put(receipt, 58, 12, account);
            FixedRecord.Put(receipt, 70, 5, FixedRecord.Digits(line.DebtorAbi, 5));
            FixedRecord.Put(receipt, 75, 5, FixedRecord.Digits(line.DebtorCab, 5));
            FixedRecord.Put(receipt, 92, 5, sia);
            FixedRecord.Put(receipt, 97, 1, "4");
            FixedRecord.Put(receipt, 98, 16, line.EndToEndId.PadLeft(16, '0')[^16..]);
            FixedRecord.Put(receipt, 120, 1, "E");
            records.Add(new string(receipt));

            var creditorRecord = Record("20", progressive);
            var name = FixedRecord.Ascii(context.CreditorName).PadRight(96);
            for (var index = 0; index < 4; index++)
            {
                FixedRecord.Put(creditorRecord, 11 + (index * 24), 24, name.Substring(index * 24, 24));
            }

            records.Add(new string(creditorRecord));
            records.Add(With("30", progressive, (11, 30, FixedRecord.Ascii(line.DebtorName)), (41, 16, line.DebtorFiscalId.ToUpperInvariant())));
            records.Add(With(
                "40",
                progressive,
                (11, 30, FixedRecord.Ascii(line.DebtorStreet)),
                (41, 5, FixedRecord.Digits(line.DebtorPostalCode, 5)),
                (46, 24, FixedRecord.Ascii(line.DebtorCity)),
                (70, 2, line.DebtorProvince.ToUpperInvariant())));
            var text = string.Create(CultureInfo.InvariantCulture, $"FATTURA {line.InvoiceNumber} DEL {line.InvoiceDate:dd'/'MM'/'yyyy}");
            records.Add(With("50", progressive, (11, 90, FixedRecord.Ascii(text)), (101, 16, context.CreditorFiscalId.ToUpperInvariant())));
            records.Add(With("51", progressive, (11, 10, line.EndToEndId.PadLeft(10, '0')[^10..]), (21, 20, FixedRecord.Ascii(context.CreditorName))));
            records.Add(new string(Record("70", progressive)));
        }

        var count = records.Count + 1;
        records.Add(Envelope("EF", sia, abi, date, support, footer =>
        {
            FixedRecord.Put(footer, 46, 7, progressive.ToString("0000000", CultureInfo.InvariantCulture));
            FixedRecord.Put(footer, 53, 15, new string('0', 15));
            FixedRecord.Put(footer, 68, 15, FixedRecord.Cents(lines.Sum(l => l.Amount), 15));
            FixedRecord.Put(footer, 83, 7, count.ToString("0000000", CultureInfo.InvariantCulture));
        }));
        return string.Join("\r\n", records) + "\r\n";
    }

    /// <summary>Reads the unpaid receipts of a returned flow.</summary>
    /// <param name="content">The file.</param>
    /// <returns>The returns.</returns>
    public static IReadOnlyList<ParsedReturn> ParseReturns(string content)
    {
        List<ParsedReturn> returns = [];
        string? receipt = null;
        foreach (var row in FixedRecord.Rows(content).Where(r => r.Length >= 46))
        {
            var type = row.Substring(1, 2);
            if (string.Equals(type, "14", StringComparison.Ordinal))
            {
                receipt = row;
            }
            else if (string.Equals(type, "51", StringComparison.Ordinal) && receipt is not null)
            {
                var reason = receipt.Substring(30, 2).Trim();
                _ = long.TryParse(receipt.AsSpan(33, 13), NumberStyles.Integer, CultureInfo.InvariantCulture, out var cents);
                returns.Add(new ParsedReturn(row.Substring(10, 10).Trim(), ReturnReasonCatalog.ToIso(string.Equals(reason, "00", StringComparison.Ordinal) ? string.Empty : reason, "CBI"))
                {
                    ReasonSource = "CBI",
                    ReturnType = "UNPAID_RIBA",
                    Amount = cents / 100m,
                    ReturnDate = DateOnly.TryParseExact(receipt.AsSpan(22, 6), "ddMMyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null,
                });
                receipt = null;
            }
        }

        return returns;
    }

    private static char[] Record(string type, int progressive)
    {
        var record = FixedRecord.Blank(Length);
        FixedRecord.Put(record, 2, 2, type);
        FixedRecord.Put(record, 4, 7, progressive.ToString("0000000", CultureInfo.InvariantCulture));
        return record;
    }

    private static string With(string type, int progressive, params (int Position, int Length, string Value)[] fields)
    {
        var record = Record(type, progressive);
        foreach (var (position, length, value) in fields)
        {
            FixedRecord.Put(record, position, length, value);
        }

        return new string(record);
    }

    private static string Envelope(string type, string sia, string abi, string date, string support, Action<char[]> extra)
    {
        var record = FixedRecord.Blank(Length);
        FixedRecord.Put(record, 2, 2, type);
        FixedRecord.Put(record, 4, 5, sia);
        FixedRecord.Put(record, 9, 5, abi);
        FixedRecord.Put(record, 14, 6, date);
        FixedRecord.Put(record, 20, 20, support);
        FixedRecord.Put(record, 114, 1, "E");
        extra(record);
        return new string(record);
    }
}
