// <copyright file="RibaFlatFileBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Writes the Ri.Ba. CBI flat file (Laravel "RibaFlatFileBuilder"): an IB header, seven 120-character records per receipt (14, 20, 30,
/// 40, 50, 51 and 70) and an EF trailer, with CRLF line ends. The positions come from the public ING addendum to CBI-RIB-001 v6.02 (2016),
/// cross-checked with its sample file: the CBI document itself was not read, so a bank must accept a test file before production use.
/// </summary>
public static partial class RibaFlatFileBuilder
{
    /// <summary>The length of a record.</summary>
    public const int RecordLength = 120;

    private const string ReasonCode = "30000";

    private static readonly Dictionary<char, string> Transliterations = new()
    {
        ['ß'] = "ss",
        ['æ'] = "ae",
        ['Æ'] = "AE",
        ['œ'] = "oe",
        ['Œ'] = "OE",
        ['ø'] = "o",
        ['Ø'] = "O",
        ['đ'] = "d",
        ['Đ'] = "D",
        ['ł'] = "l",
        ['Ł'] = "L",
    };

    [GeneratedRegex(@"[^a-zA-Z0-9/\- :().,'+$]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Forbidden { get; }

    /// <summary>
    /// Builds the file of a presentation.
    /// </summary>
    /// <param name="siaCode">The SIA code of the creditor.</param>
    /// <param name="receipts">The receipts, in the order of their numbers.</param>
    /// <param name="creditor">The creditor.</param>
    /// <param name="supportName">The name of the support (the reference of the batch).</param>
    /// <param name="createdAt">When the file is created.</param>
    /// <returns>The file text.</returns>
    /// <exception cref="InvalidOperationException">A number does not fit its field.</exception>
    public static string Build(string siaCode, IReadOnlyList<RibaFileReceipt> receipts, RibaCreditor creditor, string supportName, DateTime createdAt)
    {
        ArgumentNullException.ThrowIfNull(siaCode);
        ArgumentNullException.ThrowIfNull(receipts);
        ArgumentNullException.ThrowIfNull(creditor);
        ArgumentNullException.ThrowIfNull(supportName);
        var date = createdAt.ToString("ddMMyy", CultureInfo.InvariantCulture);
        var total = 0m;
        var records = new List<string>
        {
            Record((1, 1, " "), (2, 3, "IB"), (4, 8, siaCode), (9, 13, creditor.Bank.Abi), (14, 19, date), (20, 39, supportName), (105, 105, "1"), (106, 106, "$"), (114, 114, "E"), (116, 120, "00000")),
        };
        for (var index = 0; index < receipts.Count; index++)
        {
            total += receipts[index].Receipt.Amount;
            records.AddRange(ReceiptRecords(receipts[index], index + 1, siaCode, creditor));
        }

        records.Add(Record(
            (1, 1, " "),
            (2, 3, "EF"),
            (4, 8, siaCode),
            (9, 13, creditor.Bank.Abi),
            (14, 19, date),
            (20, 39, supportName),
            (46, 52, Digits(receipts.Count, 7)),
            (53, 67, Digits(Cents(total), 15)),
            (68, 82, Digits(0, 15)),
            (83, 89, Digits(records.Count + 1, 7)),
            (114, 114, "E")));
        return string.Join("\r\n", records) + "\r\n";
    }

    private static List<string> ReceiptRecords(RibaFileReceipt item, int sequence, string sia, RibaCreditor creditor)
    {
        var receipt = item.Receipt;
        var number = Digits(sequence, 7);
        (int, int, string)[] Head(string type) => [(1, 1, " "), (2, 3, type), (4, 10, number)];
        var reference = "FATT. " + item.InvoiceNumber + " DEL " + item.InvoiceDate?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        return
        [
            Record(
                [
                    .. Head("14"),
                    (23, 28, receipt.DueDate.ToString("ddMMyy", CultureInfo.InvariantCulture)),
                    (29, 33, ReasonCode),
                    (34, 46, Digits(Cents(receipt.Amount), 13)),
                    (47, 47, "-"),
                    (48, 52, creditor.Bank.Abi),
                    (53, 57, creditor.Bank.Cab),
                    (58, 69, creditor.Bank.Account.PadLeft(12, '0')),
                    (70, 74, receipt.DebtorAbi),
                    (75, 79, receipt.DebtorCab),
                    (92, 96, sia),
                    (97, 97, "4"),
                    (120, 120, "E"),
                ]),
            Record([.. Head("20"), (11, 34, creditor.Name)]),
            Record([.. Head("30"), (11, 40, receipt.DebtorName), (71, 86, receipt.DebtorTaxCode)]),
            Record([.. Head("40"), (11, 40, receipt.DebtorAddress), (41, 45, receipt.DebtorPostalCode), (46, 70, receipt.DebtorCity)]),
            Record([.. Head("50"), (11, 50, reference), (101, 116, creditor.TaxCode)]),
            Record([.. Head("51"), (11, 20, Digits(receipt.ReceiptNumber, 10)), (21, 40, creditor.Name)]),
            Record(Head("70")),
        ];
    }

    private static string Record(params (int From, int To, string Value)[] fields)
    {
        var line = new char[RecordLength];
        Array.Fill(line, ' ');
        foreach (var (from, to, value) in fields)
        {
            var length = to - from + 1;
            var text = Clean(value);
            if (text.Length > length)
            {
                text = text[..length];
            }

            text.CopyTo(0, line, from - 1, text.Length);
        }

        return new string(line);
    }

    private static string Clean(string value)
    {
        var plain = new StringBuilder(value.Length);
        foreach (var character in value.Normalize(NormalizationForm.FormD))
        {
            if (Transliterations.TryGetValue(character, out var replacement))
            {
                _ = plain.Append(replacement);
            }
            else if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                _ = plain.Append(character);
            }
        }

        return Forbidden.Replace(plain.ToString(), " ");
    }

    private static long Cents(decimal amount) => (long)decimal.Truncate(amount * 100m);

    private static string Digits(long value, int length)
    {
        var text = value.ToString(CultureInfo.InvariantCulture);
        return text.Length > length
            ? throw new InvalidOperationException($"Value {text} does not fit {length.ToString(CultureInfo.InvariantCulture)} digits of a Ri.Ba. record.")
            : text.PadLeft(length, '0');
    }
}
