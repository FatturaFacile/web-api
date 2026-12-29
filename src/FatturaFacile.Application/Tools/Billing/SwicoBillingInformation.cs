// <copyright file="SwicoBillingInformation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>The structured billing information of a QR-bill in the Swico "S1" syntax.</summary>
public static class SwicoBillingInformation
{
    /// <summary>Builds the information.</summary>
    /// <param name="number">The invoice number.</param>
    /// <param name="date">The invoice date.</param>
    /// <param name="vatNumber">The VAT number, of which the digits are kept; none without VAT.</param>
    /// <param name="vatRows">The VAT per rate; empty without VAT.</param>
    /// <param name="termDays">The days to pay.</param>
    /// <returns>The text.</returns>
    public static string Build(string number, DateOnly date, string? vatNumber, IReadOnlyList<BillingVatDto> vatRows, int termDays)
    {
        ArgumentNullException.ThrowIfNull(number);
        ArgumentNullException.ThrowIfNull(vatRows);
        var text = new StringBuilder("//S1/10/")
            .Append(number.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("/", "\\/", StringComparison.Ordinal))
            .Append(CultureInfo.InvariantCulture, $"/11/{date:yyMMdd}");
        var digits = string.Concat((vatNumber ?? string.Empty).Where(char.IsAsciiDigit));
        if (digits.Length > 0)
        {
            _ = text.Append("/30/").Append(digits);
        }

        if (vatRows.Count > 0)
        {
            _ = text.Append("/32/").AppendJoin(';', vatRows.Select(row => string.Create(CultureInfo.InvariantCulture, $"{row.Rate:0.##}:{row.Taxable:0.00}")));
        }

        return text.Append(CultureInfo.InvariantCulture, $"/40/0:{termDays}").ToString();
    }
}
