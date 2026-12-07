// <copyright file="FecWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Fec;

/// <summary>
/// Writes the Fichier des Ecritures Comptables (art. A47 A-1 LPF): a tab-separated text file with the 18 columns of the standard, one
/// row per journal line, CRLF, UTF-8 without a byte order mark, amounts with a decimal comma and dates as yyyyMMdd. The file name is
/// the SIREN of the company, "FEC" and the closing date of the fiscal year.
/// </summary>
public static class FecWriter
{
    /// <summary>
    /// The content type of the file.
    /// </summary>
    public const string ContentType = "text/plain; charset=UTF-8";

    /// <summary>
    /// The SIREN written when the company has no French registration number.
    /// </summary>
    public const string UnknownSiren = "000000000";

    private const int SirenLength = 9;
    private const string DateFormat = "yyyyMMdd";

    private static readonly string[] Columns =
    [
        "JournalCode", "JournalLib", "EcritureNum", "EcritureDate", "CompteNum", "CompteLib", "CompAuxNum", "CompAuxLib", "PieceRef",
        "PieceDate", "EcritureLib", "Debit", "Credit", "EcritureLet", "DateLet", "ValidDate", "Montantdevise", "Idevise",
    ];

    /// <summary>
    /// Finds the SIREN of a company: the nine digits of the fiscal code, or the last nine digits of a French VAT number
    /// ("FR" and 11 digits).
    /// </summary>
    /// <param name="fiscalCode">The fiscal code.</param>
    /// <param name="vatNumber">The VAT number.</param>
    /// <returns>The SIREN, or <see cref="UnknownSiren"/> when neither holds one.</returns>
    public static string Siren(string? fiscalCode, string? vatNumber)
    {
        var fiscal = Digits(fiscalCode);
        if (fiscal.Length == SirenLength)
        {
            return fiscal;
        }

        var vat = vatNumber?.Trim() ?? string.Empty;
        var digits = Digits(vat);
        return vat.StartsWith("FR", StringComparison.OrdinalIgnoreCase) && digits.Length == SirenLength + 2
            ? digits[2..]
            : UnknownSiren;
    }

    /// <summary>
    /// Gets the file name of the export of a fiscal year.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="siren">The SIREN of the company.</param>
    /// <returns>The file name, as "123456789FEC20261231.txt".</returns>
    public static string FileName(FiscalYear year, string siren)
    {
        ArgumentNullException.ThrowIfNull(year);
        ArgumentNullException.ThrowIfNull(siren);
        return siren + "FEC" + year.EndDate.ToString(DateFormat, CultureInfo.InvariantCulture) + ".txt";
    }

    /// <summary>
    /// Writes the file of the entries of a year.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="siren">The SIREN of the company.</param>
    /// <param name="entries">The entries, in order.</param>
    /// <param name="linesByEntry">The lines of each entry.</param>
    /// <param name="accountsById">The accounts of the lines.</param>
    /// <param name="accountingCurrency">The accounting currency of the tenant.</param>
    /// <returns>The file.</returns>
    public static LedgerExportFile Write(
        FiscalYear year,
        string siren,
        IReadOnlyList<JournalEntry> entries,
        ILookup<Guid, JournalLine> linesByEntry,
        IReadOnlyDictionary<Guid, LedgerAccount> accountsById,
        string accountingCurrency)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(linesByEntry);
        ArgumentNullException.ThrowIfNull(accountsById);
        var text = new StringBuilder();
        _ = text.AppendJoin('\t', Columns).Append("\r\n");
        foreach (var entry in entries)
        {
            foreach (var line in linesByEntry[entry.Id].OrderBy(l => l.LineNumber))
            {
                var account = accountsById.GetValueOrDefault(line.AccountId);
                _ = text.AppendJoin('\t', Row(entry, line, account, accountingCurrency).Select(Clean)).Append("\r\n");
            }
        }

        return new LedgerExportFile(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(text.ToString()), ContentType, FileName(year, siren));
    }

    private static string Digits(string? value) => new([.. (value ?? string.Empty).Where(char.IsAsciiDigit)]);

    private static string Clean(string value) => value.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');

    private static string Date(DateOnly value) => value.ToString(DateFormat, CultureInfo.InvariantCulture);

    private static string Amount(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');

    private static string Partner(JournalLine line)
    {
        var id = line.PartnerType is null ? null : line.PartnerId;
        return id?.ToString("D", CultureInfo.InvariantCulture) ?? string.Empty;
    }

    private static string[] Row(JournalEntry entry, JournalLine line, LedgerAccount? account, string accountingCurrency)
    {
        var foreign = !string.Equals(line.Currency, accountingCurrency, StringComparison.OrdinalIgnoreCase);
        var number = entry.JournalNumber?.ToString(CultureInfo.InvariantCulture) ?? entry.EntryNumber;
        return
        [
            entry.JournalType,
            entry.JournalType,
            number,
            Date(entry.PostingDate),
            account?.AccountCode ?? string.Empty,
            account?.Name ?? string.Empty,
            Partner(line),
            line.PartnerType ?? string.Empty,
            entry.DocumentNumber ?? entry.EntryNumber,
            Date(entry.DocumentDate),
            line.Description,
            Amount(line.LedgerDebit()),
            Amount(line.LedgerCredit()),
            line.ClearingReference ?? string.Empty,
            string.Empty,
            Date(entry.PostedAt is { } posted ? DateOnly.FromDateTime(posted) : entry.PostingDate),
            foreign ? Amount(Math.Max(line.DebitAmount, line.CreditAmount)) : string.Empty,
            foreign ? line.Currency : string.Empty,
        ];
    }
}
