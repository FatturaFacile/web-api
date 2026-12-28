// <copyright file="IntercompanyClassifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The classification of a pair, first rule that applies: no counterpart (timing while the document is not older than the
/// date tolerance, else missing counterpart), currency or rate difference (fx), net difference (amount), tax difference
/// (tax), and a draft counterpart, a booking outside the date tolerance or a payment lag (timing).
/// </summary>
public static class IntercompanyClassifier
{
    private const decimal RateGapTolerance = 0.001m;

    /// <summary>Compares a document with its counterpart.</summary>
    /// <param name="issued">The issued document.</param>
    /// <param name="received">The supplier document, when one was found.</param>
    /// <param name="asOf">The date of the reconciliation.</param>
    /// <param name="amountTolerance">The amount tolerance of the group.</param>
    /// <param name="dateToleranceDays">The date tolerance of the group.</param>
    /// <returns>The verdict.</returns>
    public static IntercompanyVerdict Classify(IntercompanyIssuedSide issued, IntercompanyReceivedSide? received, DateOnly asOf, decimal amountTolerance, int dateToleranceDays)
    {
        ArgumentNullException.ThrowIfNull(issued);
        if (received is null)
        {
            var recent = Math.Abs(asOf.DayNumber - issued.Date.DayNumber) <= dateToleranceDays;
            return new IntercompanyVerdict(
                recent ? IntercompanyVocabulary.TimingAnomaly : IntercompanyVocabulary.MissingCounterpartAnomaly,
                recent ? "in_transit" : "missing_in_counterparty",
                issued.Amount,
                issued.GroupAmount);
        }

        var difference = issued.Amount - received.Amount;
        var group = issued.GroupAmount - received.GroupAmount;
        if (!string.Equals(issued.Currency, received.Currency, StringComparison.OrdinalIgnoreCase))
        {
            return new IntercompanyVerdict(IntercompanyVocabulary.FxAnomaly, "currency_mismatch", difference, group);
        }

        var (anomaly, reason) = SameCurrency(issued, received, difference, group, amountTolerance, dateToleranceDays);
        return new IntercompanyVerdict(anomaly, reason, difference, group);
    }

    private static (string Anomaly, string? Reason) SameCurrency(
        IntercompanyIssuedSide issued,
        IntercompanyReceivedSide received,
        decimal difference,
        decimal group,
        decimal amountTolerance,
        int dateToleranceDays)
    {
        if (Math.Abs(difference) > amountTolerance)
        {
            return Math.Abs(issued.Amount - issued.Tax - received.Net) <= amountTolerance
                ? (IntercompanyVocabulary.TaxAnomaly, "tax_difference")
                : (IntercompanyVocabulary.AmountAnomaly, "amount_difference");
        }

        var issuedRate = issued.ExchangeRate ?? 1m;
        var rateGap = issuedRate > 0m ? Math.Abs(((received.ExchangeRate ?? 1m) / issuedRate) - 1m) : 0m;
        if (rateGap > RateGapTolerance && Math.Abs(group) > amountTolerance)
        {
            return (IntercompanyVocabulary.FxAnomaly, "rate_difference");
        }

        if (!received.Booked)
        {
            return (IntercompanyVocabulary.TimingAnomaly, "mirror_draft");
        }

        if (Math.Abs(received.Date.DayNumber - issued.Date.DayNumber) > dateToleranceDays)
        {
            return (IntercompanyVocabulary.TimingAnomaly, "booking_date_gap");
        }

        return string.Equals(issued.Settlement, received.Settlement, StringComparison.Ordinal)
            ? (IntercompanyVocabulary.NoAnomaly, null)
            : (IntercompanyVocabulary.TimingAnomaly, "payment_lag");
    }
}
