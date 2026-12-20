// <copyright file="PagoPaSplits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PagoPa.Gateways;
using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Works out how a payment goes to the beneficiaries of its split rules.</summary>
public static class PagoPaSplits
{
    private const decimal Hundred = 100m;

    /// <summary>Turns a validated request item into a rule.</summary>
    /// <param name="input">The item.</param>
    /// <returns>The rule.</returns>
    public static PagoPaSplitRule Normalize(PagoPaSplitInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return new PagoPaSplitRule(
            input.Iban.Value!,
            input.Label.Value,
            input.Kind.Value!,
            input.Percentage.Value,
            input.AmountCents.Value is { } cents ? (long)cents : null);
    }

    /// <summary>Gets the share of every rule in the whole amount of a debt position.</summary>
    /// <param name="rules">The rules.</param>
    /// <param name="total">The amount of the position, in cents.</param>
    /// <returns>The shares, in the order of the rules, adding up to the total.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The rules do not add up to the amount.</exception>
    public static IReadOnlyList<long> Shares(IReadOnlyList<PagoPaSplitRule> rules, long total)
    {
        ArgumentNullException.ThrowIfNull(rules);
        if (rules.Count == 0)
        {
            return [];
        }

        var shares = new long[rules.Count];
        var rest = -1;
        for (var index = 0; index < rules.Count; index++)
        {
            if (ShareOf(rules[index], total) is { } known)
            {
                shares[index] = known;
                continue;
            }

            if (rest >= 0)
            {
                throw PagoPaErrors.Invalid("splits", "Only one split can take what the others leave.");
            }

            rest = index;
        }

        var left = total - shares.Sum();
        if (left < 0 || (rest < 0 && left != 0))
        {
            throw PagoPaErrors.Invalid("splits", "The splits must add up to the amount.");
        }

        if (rest >= 0)
        {
            shares[rest] = left;
        }

        return shares;
    }

    /// <summary>Splits one payment of a debt position: the whole position, or an installment of its plan.</summary>
    /// <param name="rules">The rules.</param>
    /// <param name="shares">The shares of the whole position, see <see cref="Shares"/>.</param>
    /// <param name="defaultIban">The IBAN the payment goes to when there are no rules.</param>
    /// <param name="amount">The amount of the payment, in cents.</param>
    /// <param name="total">The amount of the whole position, in cents.</param>
    /// <returns>The transfers; none when there is nowhere to send the payment.</returns>
    public static IReadOnlyList<PagoPaTransferLine> Lines(IReadOnlyList<PagoPaSplitRule> rules, IReadOnlyList<long> shares, string? defaultIban, long amount, long total)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(shares);
        if (rules.Count == 0)
        {
            return string.IsNullOrWhiteSpace(defaultIban) ? [] : [new PagoPaTransferLine(defaultIban, Label: null, PagoPaSplitKinds.Primary, amount)];
        }

        var parts = Proportional(shares, amount, total);
        return [.. rules.Select((rule, index) => new PagoPaTransferLine(rule.Iban, rule.Label, rule.Kind, parts[index])).Where(line => line.AmountCents > 0)];
    }

    private static long? ShareOf(PagoPaSplitRule rule, long total) =>
        rule.AmountCents ?? (rule.Percentage is { } percentage ? (long)Math.Round(total * percentage / Hundred, 0, MidpointRounding.AwayFromZero) : null);

    private static long[] Proportional(IReadOnlyList<long> shares, long amount, long total)
    {
        if (amount == total)
        {
            return [.. shares];
        }

        var exact = shares.Select(share => (decimal)amount * share / total).ToArray();
        var parts = exact.Select(value => (long)decimal.Floor(value)).ToArray();
        var leftover = amount - parts.Sum();
        foreach (var index in Enumerable.Range(0, parts.Length).OrderByDescending(i => exact[i] - parts[i]).ThenBy(i => i).Take((int)leftover))
        {
            parts[index]++;
        }

        return parts;
    }
}
