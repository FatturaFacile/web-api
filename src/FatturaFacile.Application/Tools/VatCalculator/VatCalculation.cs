// <copyright file="VatCalculation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Strategies.Swiss;

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>The VAT arithmetic of the calculator: every figure is rounded to cents, halves away from zero.</summary>
public static class VatCalculation
{
    private const decimal Hundred = 100m;

    /// <summary>Calculates the rows and the totals by rate.</summary>
    /// <param name="input">A validated input.</param>
    /// <returns>The result.</returns>
    public static VatCalculationDto Calculate(VatCalculatorInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var gross = string.Equals(input.Mode, VatCalculationModes.Gross, StringComparison.Ordinal);
        var amounts = (input.Rows ?? [])
            .Where(static r => r.Amount is not null && r.Rate is not null)
            .Select(static r => (Amount: r.Amount!.Value, Rate: r.Rate!.Value))
            .ToList();

        List<VatRowDto> rows = [.. amounts.Select(a => Row(a.Amount, a.Rate, gross))];
        List<VatGroupDto> groups =
        [
            .. amounts.GroupBy(a => a.Rate).OrderByDescending(g => g.Key).Select(g => Group(g.Sum(a => a.Amount), g.Key, gross)),
        ];

        var subtotal = groups.Sum(g => g.Taxable);
        var vat = groups.Sum(g => g.Vat);
        var total = subtotal + vat;
        var rounding = input.CashRounding && string.Equals(input.Country, ToolCountries.Switzerland, StringComparison.Ordinal)
            ? new SwissTaxAndRoundingStrategy().RoundFinalAmount(total) - total
            : 0m;

        return new VatCalculationDto(ToolCountries.CurrencyOf(input.Country), rows, groups, subtotal, vat, rounding, total + rounding);
    }

    private static VatRowDto Row(decimal amount, decimal rate, bool gross)
    {
        if (gross)
        {
            var total = ToolAmounts.Round(amount);
            var net = ToolAmounts.Round(amount / (1m + (rate / Hundred)));
            return new VatRowDto(rate, net, total - net, total);
        }

        var taxable = ToolAmounts.Round(amount);
        var tax = ToolAmounts.Round(amount * rate / Hundred);
        return new VatRowDto(rate, taxable, tax, taxable + tax);
    }

    private static VatGroupDto Group(decimal sum, decimal rate, bool gross)
    {
        if (gross)
        {
            var total = ToolAmounts.Round(sum);
            var net = ToolAmounts.Round(total / (1m + (rate / Hundred)));
            return new VatGroupDto(rate, net, total - net);
        }

        return new VatGroupDto(rate, ToolAmounts.Round(sum), ToolAmounts.Round(sum * rate / Hundred));
    }
}
