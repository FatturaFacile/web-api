// <copyright file="MultiVatAllocator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// Splits an amount over the VAT rates of a document in proportion to their weight, to the exact cent (Laravel
/// "MultiVatProportionalAllocator"). The Largest Remainder (Hamilton) method gives every rate the whole cents of its quota and hands the
/// cents left over to the rates with the biggest fractional remainders, so the slices always add up to the requested amount with no
/// rounding drift. The VAT of a slice is the VAT of its net at its rate, rounded to the cent, which is what the invoice computes for the
/// same lines.
/// </summary>
public static class MultiVatAllocator
{
    private const decimal Hundred = 100m;

    /// <summary>Splits a net amount: the nets add up to the amount exactly, each rate adds its own VAT on top.</summary>
    /// <param name="net">The net to split.</param>
    /// <param name="bases">The net of the source per VAT rate.</param>
    /// <returns>The slices, by rate.</returns>
    /// <exception cref="InvalidOperationException">The source has no positive VAT base.</exception>
    public static IReadOnlyList<VatSlice> AllocateNet(decimal net, IReadOnlyList<VatBase> bases)
    {
        ArgumentNullException.ThrowIfNull(bases);
        var slices = new List<VatSlice>();
        foreach (var (rate, cents) in Hamilton(ToCents(net), Weights(bases, gross: false)))
        {
            if (cents != 0)
            {
                slices.Add(Slice(rate, cents / Hundred));
            }
        }

        return slices;
    }

    /// <summary>
    /// Splits a gross amount: the grosses add up to the amount whenever the cents are attainable at every rate. A gross a rate cannot
    /// reach (22 % goes 100.00, 100.02, ...) takes the nearest net the rate can reach, and <see cref="Drift"/> reports what is left.
    /// </summary>
    /// <param name="gross">The gross to split.</param>
    /// <param name="bases">The net of the source per VAT rate.</param>
    /// <returns>The slices, by rate.</returns>
    /// <exception cref="InvalidOperationException">The source has no positive VAT base.</exception>
    public static IReadOnlyList<VatSlice> AllocateGross(decimal gross, IReadOnlyList<VatBase> bases)
    {
        ArgumentNullException.ThrowIfNull(bases);
        var slices = new List<VatSlice>();
        foreach (var (rate, cents) in Hamilton(ToCents(gross), Weights(bases, gross: true)))
        {
            if (cents == 0)
            {
                continue;
            }

            var target = cents / Hundred;
            var net = DocumentTotalsCalculator.Round(target / (1m + (rate / Hundred)));
            var best = Slice(rate, net);
            foreach (var step in new[] { -0.02m, -0.01m, 0.01m, 0.02m })
            {
                var candidate = Slice(rate, net + step);
                if (Math.Abs(candidate.Gross - target) < Math.Abs(best.Gross - target))
                {
                    best = candidate;
                }
            }

            slices.Add(best);
        }

        return slices;
    }

    /// <summary>Gets the difference between a requested gross and the grosses of its slices (zero when the split is exact).</summary>
    /// <param name="requestedGross">The gross requested.</param>
    /// <param name="slices">The slices.</param>
    /// <returns>The difference.</returns>
    public static decimal Drift(decimal requestedGross, IReadOnlyList<VatSlice> slices)
    {
        ArgumentNullException.ThrowIfNull(slices);
        return DocumentTotalsCalculator.Round(DocumentTotalsCalculator.Round(requestedGross) - slices.Sum(s => s.Gross));
    }

    /// <summary>Builds the slice of a net at a rate.</summary>
    /// <param name="rate">The VAT rate in percent.</param>
    /// <param name="net">The net.</param>
    /// <returns>The slice.</returns>
    public static VatSlice Slice(decimal rate, decimal net)
    {
        var rounded = DocumentTotalsCalculator.Round(net);
        var vat = DocumentTotalsCalculator.Round(rounded * rate / Hundred);
        return new VatSlice(rate, rounded, vat, DocumentTotalsCalculator.Round(rounded + vat));
    }

    private static List<(decimal Rate, decimal Weight)> Weights(IReadOnlyList<VatBase> bases, bool gross)
    {
        var weights = new SortedDictionary<decimal, decimal>();
        foreach (var vatBase in bases)
        {
            var rate = DocumentTotalsCalculator.Round(vatBase.Rate);
            var weight = gross ? vatBase.Net * (1m + (rate / Hundred)) : vatBase.Net;
            if (weight > 0m)
            {
                weights[rate] = weights.GetValueOrDefault(rate) + weight;
            }
        }

        return weights.Count == 0
            ? throw new InvalidOperationException("The source has no positive VAT base to split an amount over.")
            : [.. weights.Select(pair => (pair.Key, pair.Value))];
    }

    private static List<(decimal Rate, long Cents)> Hamilton(long totalCents, List<(decimal Rate, decimal Weight)> weights)
    {
        var sum = weights.Sum(w => w.Weight);
        var parts = new List<(decimal Rate, decimal Weight, long Whole, decimal Remainder)>();
        foreach (var (rate, weight) in weights)
        {
            var quota = totalCents * weight / sum;
            var floor = Math.Floor(quota);
            parts.Add((rate, weight, (long)floor, quota - floor));
        }

        var left = totalCents - parts.Sum(p => p.Whole);
        var order = parts.OrderByDescending(p => p.Remainder).ThenByDescending(p => p.Weight).ThenBy(p => p.Rate).Select(p => p.Rate).ToList();
        var whole = parts.ToDictionary(p => p.Rate, p => p.Whole);
        for (var index = 0; left > 0; left--, index++)
        {
            whole[order[index % order.Count]]++;
        }

        return [.. parts.Select(p => (p.Rate, whole[p.Rate]))];
    }

    private static long ToCents(decimal amount) => (long)(DocumentTotalsCalculator.Round(amount) * Hundred);
}
