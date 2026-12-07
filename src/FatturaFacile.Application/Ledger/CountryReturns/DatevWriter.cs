// <copyright file="DatevWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Writes the DATEV booking batch (Buchungsstapel, format EXTF 510) of the posted journals of a period (Laravel
/// "CountryVatReturnController@datev"). No Laravel source was available, so the file is designed from the DATEV format: a header
/// record, the column names, then a row per journal line with the amount, the debit or credit mark, the currency, the account, the
/// counter account (the first line of the journal on the other side), the document date (DDMM), the journal number and the text. The
/// file is ISO-8859-1 encoded, the values are separated by semicolons and the amounts have a decimal comma.
/// </summary>
public static class DatevWriter
{
    /// <summary>
    /// The consultant number written when the request has none.
    /// </summary>
    public const int DefaultConsultantNumber = 1001;

    /// <summary>
    /// The client number written when the request has none.
    /// </summary>
    public const int DefaultClientNumber = 1;

    /// <summary>
    /// The length of the account numbers when the request has none.
    /// </summary>
    public const int DefaultAccountLength = 4;

    /// <summary>
    /// The media type of the file.
    /// </summary>
    public const string ContentType = "text/csv; charset=ISO-8859-1";

    private const int DocumentFieldLength = 36;
    private const int TextLength = 60;
    private const char Separator = ';';
    private const string LineEnd = "\r\n";

    private static readonly string[] Columns =
    [
        "Umsatz (ohne Soll/Haben-Kz)", "Soll/Haben-Kennzeichen", "WKZ Umsatz", "Kurs", "Basis-Umsatz", "WKZ Basis-Umsatz", "Konto",
        "Gegenkonto (ohne BU-Schluessel)", "BU-Schluessel", "Belegdatum", "Belegfeld 1", "Belegfeld 2", "Skonto", "Buchungstext",
    ];

    /// <summary>
    /// Turns an account code into the account number of the batch: the digits of the code, filled with zeros on the right or cut
    /// to the length.
    /// </summary>
    /// <param name="code">The account code.</param>
    /// <param name="length">The length of the account numbers.</param>
    /// <returns>The account number.</returns>
    public static string AccountNumber(string code, int length)
    {
        ArgumentNullException.ThrowIfNull(code);
        var digits = new string([.. code.Where(char.IsAsciiDigit)]);
        return digits.Length >= length ? digits[..length] : digits.PadRight(length, '0');
    }

    /// <summary>
    /// Writes the batch.
    /// </summary>
    /// <param name="header">The header values.</param>
    /// <param name="entries">The journals, in order.</param>
    /// <param name="linesByEntry">The lines of each journal.</param>
    /// <param name="accountsById">The accounts of the lines.</param>
    /// <returns>The file.</returns>
    public static LedgerExportFile Write(
        DatevHeader header,
        IReadOnlyList<JournalEntry> entries,
        ILookup<Guid, JournalLine> linesByEntry,
        IReadOnlyDictionary<Guid, LedgerAccount> accountsById)
    {
        ArgumentNullException.ThrowIfNull(header);
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(linesByEntry);
        ArgumentNullException.ThrowIfNull(accountsById);
        List<string> rows = [HeaderRecord(header), string.Join(Separator, Columns)];
        foreach (var entry in entries)
        {
            var lines = linesByEntry[entry.Id].OrderBy(l => l.LineNumber).ToList();
            foreach (var line in lines)
            {
                var debit = line.FunctionalDebit ?? line.DebitAmount;
                var credit = line.FunctionalCredit ?? line.CreditAmount;
                if (debit <= 0m && credit <= 0m)
                {
                    continue;
                }

                var isDebit = debit > 0m;
                var counter = lines.FirstOrDefault(l => (isDebit ? (l.FunctionalCredit ?? l.CreditAmount) : (l.FunctionalDebit ?? l.DebitAmount)) > 0m);
                rows.Add(Row(header, entry, line, isDebit ? debit : credit, isDebit, counter, accountsById));
            }
        }

        var name = $"EXTF_Buchungsstapel_{header.From.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}_{header.To.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.csv";
        return new LedgerExportFile(Encoding.Latin1.GetBytes(string.Join(LineEnd, rows) + LineEnd), ContentType, name);
    }

    private static string HeaderRecord(DatevHeader header)
    {
        string[] fields =
        [
            "\"EXTF\"",
            "510",
            "21",
            "\"Buchungsstapel\"",
            "12",
            header.Created.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture),
            string.Empty,
            "\"FF\"",
            "\"\"",
            "\"\"",
            header.ConsultantNumber.ToString(CultureInfo.InvariantCulture),
            header.ClientNumber.ToString(CultureInfo.InvariantCulture),
            new DateOnly(header.From.Year, 1, 1).ToString("yyyyMMdd", CultureInfo.InvariantCulture),
            header.AccountLength.ToString(CultureInfo.InvariantCulture),
            header.From.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
            header.To.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
            "\"\"",
            "\"\"",
            "1",
            "0",
            "0",
            Quote(header.Currency),
        ];
        return string.Join(Separator, fields);
    }

    private static string Row(
        DatevHeader header,
        JournalEntry entry,
        JournalLine line,
        decimal amount,
        bool isDebit,
        JournalLine? counter,
        IReadOnlyDictionary<Guid, LedgerAccount> accountsById)
    {
        var account = accountsById.TryGetValue(line.AccountId, out var found) ? AccountNumber(found.AccountCode, header.AccountLength) : AccountNumber(string.Empty, header.AccountLength);
        var against = counter is not null && accountsById.TryGetValue(counter.AccountId, out var other) ? AccountNumber(other.AccountCode, header.AccountLength) : string.Empty;
        var description = string.IsNullOrWhiteSpace(line.Description) ? entry.Description : line.Description;
        string[] fields =
        [
            Amount(amount),
            isDebit ? "S" : "H",
            Quote(header.Currency),
            string.Empty,
            string.Empty,
            string.Empty,
            account,
            against,
            string.Empty,
            entry.DocumentDate.ToString("ddMM", CultureInfo.InvariantCulture),
            Quote(Truncate(entry.EntryNumber, DocumentFieldLength)),
            string.Empty,
            string.Empty,
            Quote(Truncate(description, TextLength)),
        ];
        return string.Join(Separator, fields);
    }

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');

    private static string Truncate(string value, int length) => value.Length > length ? value[..length] : value;

    private static string Quote(string value) => "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
}
