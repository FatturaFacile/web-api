// <copyright file="ItalianVatContentHash.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// The content hash of a definitive print. The text hashed is byte for byte the one of Laravel ("json_encode" with unescaped
/// Unicode and slashes), so the prints migrated from the previous system still verify.
/// </summary>
public static class ItalianVatContentHash
{
    /// <summary>
    /// Computes the SHA-256 of the lines.
    /// </summary>
    /// <param name="lines">The lines in protocol order.</param>
    /// <returns>The lower-case hexadecimal hash.</returns>
    public static string Compute(IReadOnlyList<ItalianVatPrintLine> lines) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(Canonical(lines))));

    /// <summary>
    /// Writes the canonical JSON of the lines.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The JSON.</returns>
    public static string Canonical(IReadOnlyList<ItalianVatPrintLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var json = new StringBuilder("[");
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            _ = json.Append(index == 0 ? "{\"protocol\":" : ",{\"protocol\":").Append(line.Protocol.ToString(CultureInfo.InvariantCulture));
            Append(json, "date", line.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            Append(json, "document_number", line.DocumentNumber);
            Append(json, "description", line.Description);
            Append(json, "taxable", ItalianVatMoney.Text(line.Taxable));
            Append(json, "rate", ItalianVatMoney.Text(line.Rate));
            Append(json, "vat", ItalianVatMoney.Text(line.Vat));
            Append(json, "deductible_vat", ItalianVatMoney.Text(line.DeductibleVat));
            if (line.Quantity is { } quantity)
            {
                Append(json, "quantity", quantity.ToString("F3", CultureInfo.InvariantCulture));
            }
            else
            {
                Append(json, "nature", line.Nature ?? string.Empty);
            }

            _ = json.Append('}');
        }

        return json.Append(']').ToString();
    }

    private static void Append(StringBuilder json, string name, string value)
    {
        _ = json.Append(",\"").Append(name).Append("\":\"");
        foreach (var character in value)
        {
            _ = character switch
            {
                '"' => json.Append("\\\""),
                '\\' => json.Append(@"\\"),
                '\b' => json.Append(@"\b"),
                '\f' => json.Append(@"\f"),
                '\n' => json.Append(@"\n"),
                '\r' => json.Append(@"\r"),
                '\t' => json.Append(@"\t"),
                < ' ' or '\u2028' or '\u2029' => json.Append(@"\u").Append(((int)character).ToString("x4", CultureInfo.InvariantCulture)),
                _ => json.Append(character),
            };
        }

        _ = json.Append('"');
    }
}
