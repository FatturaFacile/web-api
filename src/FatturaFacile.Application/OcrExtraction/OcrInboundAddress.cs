// <copyright file="OcrInboundAddress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The inbound e-mail address of a company: "ocr-{token}@{domain}".</summary>
public static class OcrInboundAddress
{
    private const string Prefix = "ocr-";

    /// <summary>Builds the address.</summary>
    /// <param name="token">The secret part of the address.</param>
    /// <param name="domain">The domain of the inbound mailbox.</param>
    /// <returns>The address.</returns>
    public static string Build(string token, string domain) => $"{Prefix}{token}@{domain}";

    /// <summary>Finds the tokens in the recipients of a message.</summary>
    /// <param name="recipients">The "To" field: addresses separated by commas or semicolons, each one possibly written as "Name &lt;address&gt;".</param>
    /// <returns>The tokens of the addresses that have the shape of an inbound address.</returns>
    public static IReadOnlyList<string> Tokens(string recipients)
    {
        ArgumentNullException.ThrowIfNull(recipients);
        var tokens = new List<string>();
        foreach (var part in recipients.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var start = part.IndexOf('<', StringComparison.Ordinal);
            var end = part.IndexOf('>', StringComparison.Ordinal);
            var address = start >= 0 && end > start ? part[(start + 1)..end] : part;
            var local = address.Split('@')[0].Trim().ToLowerInvariant();
            if (local.StartsWith(Prefix, StringComparison.Ordinal) && local.Length > Prefix.Length)
            {
                tokens.Add(local[Prefix.Length..]);
            }
        }

        return tokens;
    }
}
