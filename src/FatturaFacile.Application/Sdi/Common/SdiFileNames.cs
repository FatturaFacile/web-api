// <copyright file="SdiFileNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Sdi.Common;

/// <summary>
/// The SDI file names, "country + fiscal id _ progressive . extension".
/// </summary>
public static class SdiFileNames
{
    /// <summary>The highest counter the five base-36 characters can express (ZZZZZ).</summary>
    public const int MaximumProgressive = 60_466_175;

    private const int ProgressiveLength = 5;
    private const int Radix = 36;
    private const string Alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string FallbackFiscalId = "99999999999";

    /// <summary>
    /// Encodes a counter as five base-36 characters.
    /// </summary>
    /// <param name="counter">The counter.</param>
    /// <returns>The ProgressivoInvio.</returns>
    public static string Encode(int counter)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(counter);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(counter, MaximumProgressive);
        Span<char> text = stackalloc char[ProgressiveLength];
        var rest = counter;
        for (var index = ProgressiveLength - 1; index >= 0; index--)
        {
            text[index] = Alphabet[rest % Radix];
            rest /= Radix;
        }

        return new string(text);
    }

    /// <summary>
    /// Reads the progressive inside a file name.
    /// </summary>
    /// <param name="fileName">The file name.</param>
    /// <returns>The progressive.</returns>
    public static string ProgressiveOf(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        var tail = fileName.Split('_')[^1];
        var dot = tail.IndexOf('.', StringComparison.Ordinal);
        return dot < 0 ? tail : tail[..dot];
    }

    /// <summary>
    /// The name of a first transmission.
    /// </summary>
    /// <param name="tenant">The issuer.</param>
    /// <param name="counter">The counter.</param>
    /// <returns>The file name.</returns>
    public static string ForInvoice(Tenant tenant, int counter)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        return $"IT{FiscalIdentifier(tenant)}_{Encode(counter)}.xml";
    }

    /// <summary>
    /// The name of a revision, which honours the transmitter of the SDI configuration.
    /// </summary>
    /// <param name="tenant">The issuer.</param>
    /// <param name="configuration">The SDI configuration, if any.</param>
    /// <param name="counter">The counter.</param>
    /// <param name="extension">The extension, "xml" or "xml.p7m".</param>
    /// <returns>The file name.</returns>
    public static string ForRevision(Tenant tenant, SdiConfiguration? configuration, int counter, string extension)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentException.ThrowIfNullOrWhiteSpace(extension);
        var country = configuration?.TransmitterCountryCode ?? SdiConfiguration.DefaultCountry;
        var code = configuration?.TransmitterFiscalCode ?? FiscalIdentifier(tenant);
        return $"{country}{code}_{Encode(counter)}.{extension}";
    }

    private static string FiscalIdentifier(Tenant tenant)
    {
        var digits = string.Concat((tenant.VatNumber ?? string.Empty).Where(char.IsAsciiDigit));
        var fallback = string.IsNullOrWhiteSpace(tenant.FiscalCode) ? FallbackFiscalId : tenant.FiscalCode.ToUpperInvariant();
        return digits.Length > 0 ? digits : fallback;
    }
}
