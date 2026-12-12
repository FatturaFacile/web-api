// <copyright file="LoadUnitIdentifiers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Allocates the license plate number "LPN-000001" and the SSCC-18 of a new load unit (Laravel "SsccAllocator" and "Gs1::sscc").
/// </summary>
/// <param name="units">The load units.</param>
public sealed class LoadUnitIdentifiers(IRepository<LoadUnit> units)
{
    /// <summary>The GS1 company prefix of the SSCC (Laravel "wms_picking.sscc_company_prefix").</summary>
    public const string CompanyPrefix = "0000000";

    /// <summary>The extension digit of the SSCC.</summary>
    public const int ExtensionDigit = 3;

    /// <summary>The prefix of a generated license plate number.</summary>
    public const string LpnPrefix = "LPN-";

    /// <summary>Computes the GS1 check digit of a number.</summary>
    /// <param name="digits">The digits without the check digit.</param>
    /// <returns>The check digit.</returns>
    public static int CheckDigit(string digits)
    {
        ArgumentException.ThrowIfNullOrEmpty(digits);
        var sum = 0;
        var weight = 3;
        for (var index = digits.Length - 1; index >= 0; index--)
        {
            sum += (digits[index] - '0') * weight;
            weight = weight == 3 ? 1 : 3;
        }

        return (10 - (sum % 10)) % 10;
    }

    /// <summary>Builds an SSCC-18.</summary>
    /// <param name="companyPrefix">The GS1 company prefix (7 to 9 digits).</param>
    /// <param name="serial">The serial reference.</param>
    /// <param name="extension">The extension digit.</param>
    /// <returns>The 18 digits.</returns>
    /// <exception cref="ArgumentException">The prefix is not 7 to 9 digits or the serial does not fit.</exception>
    public static string Sscc(string companyPrefix, long serial, int extension)
    {
        ArgumentNullException.ThrowIfNull(companyPrefix);
        if (companyPrefix.Length is < 7 or > 9 || !companyPrefix.All(char.IsAsciiDigit))
        {
            throw new ArgumentException("The GS1 company prefix must be 7 to 9 digits.", nameof(companyPrefix));
        }

        var serialLength = 16 - companyPrefix.Length;
        var serialText = serial.ToString(CultureInfo.InvariantCulture);
        if (serial < 0 || serialText.Length > serialLength)
        {
            throw new ArgumentException("The serial reference does not fit the SSCC.", nameof(serial));
        }

        var body = extension.ToString(CultureInfo.InvariantCulture) + companyPrefix + serialText.PadLeft(serialLength, '0');
        return body + CheckDigit(body).ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Allocates the next license plate number of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A number no live unit has.</returns>
    public async Task<string> NextLpnAsync(CancellationToken cancellationToken)
    {
        var serial = await units.CountAsync(cancellationToken: cancellationToken).ConfigureAwait(false) + 1L;
        while (true)
        {
            var lpn = LpnPrefix + serial.ToString("D6", CultureInfo.InvariantCulture);
            if (!await units.AnyAsync(u => u.Lpn == lpn, cancellationToken).ConfigureAwait(false))
            {
                return lpn;
            }

            serial++;
        }
    }

    /// <summary>Allocates the next SSCC of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An SSCC no live unit has.</returns>
    public async Task<string> NextSsccAsync(CancellationToken cancellationToken)
    {
        var serial = await units.CountAsync(u => u.Sscc != null, cancellationToken).ConfigureAwait(false) + 1L;
        while (true)
        {
            var sscc = Sscc(CompanyPrefix, serial, ExtensionDigit);
            if (!await units.AnyAsync(u => u.Sscc == sscc, cancellationToken).ConfigureAwait(false))
            {
                return sscc;
            }

            serial++;
        }
    }
}
