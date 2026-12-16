// <copyright file="UnrealizedFxCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Currencies.Positions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>
/// The unrealised revaluation of the open monetary items and currency accounts at a period end (Laravel "UnrealizedFxRevaluator"):
/// the difference is the balance times the closing rate minus the book balance. Balances are signed (receivables and bank positive,
/// payables negative), so a positive difference is always a gain. Losses are always booked (imparity principle); a gain follows the
/// choice of the company: recognised, booked to a provision, or left out.
/// </summary>
public static class UnrealizedFxCalculator
{
    /// <summary>Values a position at the closing rate.</summary>
    /// <param name="position">The position.</param>
    /// <param name="closingRate">The units of the functional currency for one unit of the position currency.</param>
    /// <param name="gainTreatment">The treatment of a gain.</param>
    /// <returns>The revalued line.</returns>
    public static RevaluedLine Revalue(CurrencyPosition position, decimal closingRate, string gainTreatment)
    {
        ArgumentNullException.ThrowIfNull(position);
        ArgumentException.ThrowIfNullOrWhiteSpace(gainTreatment);
        var book = CurrencyAmounts.Round(position.BookValue);
        var revalued = CurrencyAmounts.Round(position.CurrencyBalance * closingRate);
        var difference = CurrencyAmounts.Round(revalued - book);
        var result = ResultOf(difference);
        return new RevaluedLine(
            position.LineType,
            position.Currency.ToUpperInvariant(),
            position.Reference,
            position.AccountId,
            position.CurrencyBalance,
            book,
            closingRate,
            revalued,
            difference,
            result,
            string.Equals(result, CurrencyFxResults.Gain, StringComparison.Ordinal) ? gainTreatment : UnrealisedGainTreatments.Recognise);
    }

    /// <summary>Totals a set of revalued lines.</summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The totals.</returns>
    public static RevaluationTotals Totals(IEnumerable<RevaluedLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var gain = 0m;
        var loss = 0m;
        var recognised = 0m;
        var deferred = 0m;
        foreach (var line in lines)
        {
            if (string.Equals(line.Result, CurrencyFxResults.Gain, StringComparison.Ordinal))
            {
                gain += line.Difference;
                if (string.Equals(line.Treatment, UnrealisedGainTreatments.Recognise, StringComparison.Ordinal))
                {
                    recognised += line.Difference;
                }
                else
                {
                    deferred += line.Difference;
                }
            }
            else if (string.Equals(line.Result, CurrencyFxResults.Loss, StringComparison.Ordinal))
            {
                loss += Math.Abs(line.Difference);
            }
        }

        var netRecognised = recognised - loss;
        return new RevaluationTotals(
            CurrencyAmounts.Round(gain),
            CurrencyAmounts.Round(loss),
            CurrencyAmounts.Round(gain - loss),
            CurrencyAmounts.Round(recognised),
            CurrencyAmounts.Round(deferred),
            netRecognised > 0m ? CurrencyAmounts.Round(netRecognised) : 0m);
    }

    private static string ResultOf(decimal difference) =>
        difference switch
        {
            0m => CurrencyFxResults.Neutral,
            > 0m => CurrencyFxResults.Gain,
            _ => CurrencyFxResults.Loss,
        };
}
