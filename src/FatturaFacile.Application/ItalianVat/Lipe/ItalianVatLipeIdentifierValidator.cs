// <copyright file="ItalianVatLipeIdentifierValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// The checks of the LIPE data that the structural schema cannot express.
/// </summary>
public static class ItalianVatLipeIdentifierValidator
{
    /// <summary>The first tax year of the communication (D.L. 193/2016).</summary>
    public const int FirstYear = 2017;

    /// <summary>The last accepted tax year.</summary>
    public const int LastYear = 2100;

    private const int LastRoleCode = 15;

    /// <summary>Checks the identifiers, the year and the period.</summary>
    /// <param name="data">The module that carries the identity.</param>
    /// <returns>The errors, empty when the data can be written to a valid file.</returns>
    public static IReadOnlyList<string> Errors(ItalianVatLipeModuleData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        List<string> errors = [];

        if (!ItalianTaxCodes.IsValidVatNumber(data.VatNumber))
        {
            errors.Add("The Partita IVA is not valid (11 digits with a correct check digit).");
        }

        if (!ItalianTaxCodes.IsValidTaxCode(data.TaxCode))
        {
            errors.Add("The company tax code is not valid.");
        }

        if (!string.IsNullOrEmpty(data.DeclarantTaxCode))
        {
            if (!ItalianTaxCodes.IsValidTaxCode(data.DeclarantTaxCode))
            {
                errors.Add("The declarant tax code is not valid.");
            }

            if (!IsRoleCode(data.DeclarantRoleCode))
            {
                errors.Add("The declarant role code must be between 1 and 15.");
            }
        }

        if (data.Year is < FirstYear or > LastYear)
        {
            errors.Add("The tax year is out of range.");
        }

        if ((data.Month is null) == (data.Quarter is null))
        {
            errors.Add("Exactly one of month and quarter must be set.");
        }

        if (data.Month is < 1 or > 12)
        {
            errors.Add("The month must be between 1 and 12.");
        }

        if (data.Quarter is < 1 or > 4)
        {
            errors.Add("The quarter must be between 1 and 4.");
        }

        return errors;
    }

    private static bool IsRoleCode(string code) =>
        int.TryParse(code, NumberStyles.None, CultureInfo.InvariantCulture, out var value)
        && value is >= 1 and <= LastRoleCode
        && string.Equals(value.ToString(CultureInfo.InvariantCulture), code, StringComparison.Ordinal);
}
