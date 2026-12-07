// <copyright file="CountryVatReturnCsvWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Writes a national VAT return as a CSV file: a header, a row per box and the totals of the return.
/// </summary>
public static class CountryVatReturnCsvWriter
{
    /// <summary>
    /// Writes a return.
    /// </summary>
    /// <param name="vatReturn">The return.</param>
    /// <returns>The CSV file, named after the form and the period.</returns>
    public static LedgerExportFile Write(CountryVatReturnDto vatReturn)
    {
        ArgumentNullException.ThrowIfNull(vatReturn);
        StringBuilder text = new();
        _ = text.Append("code,description,rate,base,amount\r\n");
        foreach (var box in vatReturn.Boxes)
        {
            _ = text
                .Append(Quote(box.Code)).Append(',')
                .Append(Quote(box.Description)).Append(',')
                .Append(Number(box.Rate)).Append(',')
                .Append(Number(box.Base)).Append(',')
                .Append(Number(box.Amount)).Append("\r\n");
        }

        Total(text, "output_vat", vatReturn.OutputVat);
        Total(text, "input_vat", vatReturn.InputVat);
        Total(text, "credit_brought_forward", vatReturn.CreditBroughtForward);
        Total(text, "payable", vatReturn.Payable);
        Total(text, "credit", vatReturn.Credit);
        var name = $"{vatReturn.Form}-{vatReturn.From}-{vatReturn.To}.csv";
        return new LedgerExportFile(Encoding.UTF8.GetBytes(text.ToString()), "text/csv", name);
    }

    private static void Total(StringBuilder text, string label, decimal amount) =>
        text.Append(label).Append(",,,,").Append(Number(amount)).Append("\r\n");

    private static string Number(decimal? value) => value?.ToString("0.00", CultureInfo.InvariantCulture) ?? string.Empty;

    private static string Quote(string value) => "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
}
