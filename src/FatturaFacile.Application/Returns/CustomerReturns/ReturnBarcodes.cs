// <copyright file="ReturnBarcodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Builds the barcode and the default shipment of a return (Laravel "ReturnEligibilityService::generateBarcode").
/// </summary>
public static class ReturnBarcodes
{
    /// <summary>The symbology of the barcode.</summary>
    public const string Format = "CODE128";

    /// <summary>The carrier of a return that names none.</summary>
    public const string DefaultCarrier = "DHL Express Reverse";

    private const string Prefix = "RMA-BC-";

    private const int CheckLength = 6;

    /// <summary>
    /// Builds the barcode of a return: its number without the dashes and a check of six hexadecimal characters.
    /// </summary>
    /// <param name="rmaNumber">The return number.</param>
    /// <returns>The barcode.</returns>
    public static string For(string rmaNumber)
    {
        ArgumentNullException.ThrowIfNull(rmaNumber);
        var check = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rmaNumber)))[..CheckLength];
        return Prefix + rmaNumber.Replace("-", string.Empty, StringComparison.Ordinal).ToUpperInvariant() + "-" + check;
    }

    /// <summary>
    /// Builds the tracking number of a return that names none.
    /// </summary>
    /// <param name="rmaNumber">The return number.</param>
    /// <returns>The tracking number.</returns>
    public static string TrackingFor(string rmaNumber)
    {
        ArgumentNullException.ThrowIfNull(rmaNumber);
        return "TRK-" + rmaNumber;
    }
}
