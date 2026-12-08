// <copyright file="ItalianVatProRataRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Deduction;

/// <summary>
/// The pro-rata recorded for a year.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Year">The year.</param>
/// <param name="DeductibleOperations">The operations that give the right to deduct.</param>
/// <param name="TotalOperations">All the operations.</param>
/// <param name="ProvisionalPercentage">The provisional percentage.</param>
/// <param name="DefinitivePercentage">The definitive percentage.</param>
/// <param name="IsDefinitive">Whether the year is closed.</param>
public sealed record ItalianVatProRataRateDto(
    Guid Id,
    int Year,
    string DeductibleOperations,
    string TotalOperations,
    int ProvisionalPercentage,
    int? DefinitivePercentage,
    bool IsDefinitive)
{
    /// <summary>Presents a rate.</summary>
    /// <param name="rate">The rate.</param>
    /// <returns>The response.</returns>
    public static ItalianVatProRataRateDto From(ItalianVatProRataRate rate)
    {
        ArgumentNullException.ThrowIfNull(rate);
        return new ItalianVatProRataRateDto(
            rate.Id,
            rate.Year,
            ItalianVatMoney.Text(rate.DeductibleOperations),
            ItalianVatMoney.Text(rate.TotalOperations),
            rate.ProvisionalPercentage,
            rate.DefinitivePercentage,
            rate.IsDefinitive);
    }
}
