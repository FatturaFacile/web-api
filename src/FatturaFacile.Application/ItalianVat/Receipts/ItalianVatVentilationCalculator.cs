// <copyright file="ItalianVatVentilationCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// Splits gross takings in proportion to the gross purchases at each rate and scorporates the VAT (Laravel
/// "ReceiptsRegisterService::ventilate"). The last part takes the rounding remainder, so the parts always add up to the takings.
/// </summary>
public static class ItalianVatVentilationCalculator
{
    private const decimal Full = 100m;

    /// <summary>Laravel divides with bcmath at ten decimals, truncating.</summary>
    private const int ShareScale = 10;

    /// <summary>
    /// Computes the split.
    /// </summary>
    /// <param name="grossTakings">The takings, VAT included.</param>
    /// <param name="purchaseBasis">The purchases by rate.</param>
    /// <returns>The split.</returns>
    /// <exception cref="BusinessRuleViolationException">The takings or the purchase basis are not usable, or a nature is missing.</exception>
    public static ItalianVatVentilationResult Ventilate(decimal grossTakings, IReadOnlyList<ItalianVatPurchaseBasisLine> purchaseBasis)
    {
        ArgumentNullException.ThrowIfNull(purchaseBasis);
        if (grossTakings <= 0m)
        {
            throw ItalianVatRefusals.TakingsNotPositive();
        }

        if (purchaseBasis.Any(item => item.Amount < 0m))
        {
            throw ItalianVatRefusals.PurchaseBasisNegative();
        }

        var basis = purchaseBasis.Sum(item => item.Amount ?? 0m);
        if (basis <= 0m)
        {
            throw ItalianVatRefusals.PurchaseBasisEmpty();
        }

        var lines = new List<ItalianVatVentilationLine>(purchaseBasis.Count);
        var allocated = 0m;
        for (var index = 0; index < purchaseBasis.Count; index++)
        {
            var item = purchaseBasis[index];
            var rate = ItalianVatMoney.Round2(item.Rate ?? 0m);
            if (rate == 0m && item.Nature is null)
            {
                throw ItalianVatRefusals.NatureRequired();
            }

            var share = Math.Round((item.Amount ?? 0m) / basis, ShareScale, MidpointRounding.ToZero);
            var gross = index == purchaseBasis.Count - 1
                ? ItalianVatMoney.Round2(grossTakings - allocated)
                : ItalianVatMoney.Round2(grossTakings * share);
            allocated = ItalianVatMoney.Round2(allocated + gross);
            var taxable = ItalianVatMoney.Round2(gross * Full / (Full + rate));
            lines.Add(new ItalianVatVentilationLine(
                rate,
                rate == 0m ? item.Nature : null,
                ItalianVatMoney.Round2(share * Full),
                gross,
                taxable,
                ItalianVatMoney.Round2(gross - taxable)));
        }

        return new ItalianVatVentilationResult(lines, lines.Sum(line => line.Taxable), lines.Sum(line => line.Vat));
    }
}
