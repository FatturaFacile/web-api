// <copyright file="ReconciliationMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.AiCognitive.Common;

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// Finds the invoices a bank movement most likely pays (Laravel "AccountingCopilotService::bestMatch"). The signals are the amount, the
/// invoice number in the payment text, the similarity of the customer name, a local semantic similarity (feature hashing, no data leaves
/// the installation) and the distance of the dates. A payment that equals the sum of two or three open invoices of one customer is a
/// grouped payment.
/// </summary>
public static partial class ReconciliationMatcher
{
    /// <summary>The difference between the payment and the open amount that still counts as equal.</summary>
    public const decimal AmountTolerance = 0.05m;

    /// <summary>The days between the booking and the invoice within which the dates support the match.</summary>
    public const int DateWindowDays = 45;

    /// <summary>The score from which a match is of normal priority in the queue.</summary>
    public const decimal AutoThreshold = 0.9m;

    private const int MaxGroupedRows = 12;

    private const int MinTokenLength = 3;

    [GeneratedRegex(@"[^\p{L}\d]+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NonWord { get; }

    /// <summary>Finds the best match of a payment.</summary>
    /// <param name="payment">The payment.</param>
    /// <param name="invoices">The invoices that are not fully paid.</param>
    /// <returns>The match, or <see langword="null"/> when no invoice fits.</returns>
    public static ReconciliationMatch? Best(IncomingPayment payment, IReadOnlyList<OpenInvoice> invoices)
    {
        ArgumentNullException.ThrowIfNull(payment);
        ArgumentNullException.ThrowIfNull(invoices);
        var haystack = (payment.Description + " " + (payment.Reference ?? string.Empty)).ToLowerInvariant();
        var candidates = invoices.Where(i => string.Equals(i.Currency, payment.Currency, StringComparison.Ordinal) && i.Open > 0m).ToList();
        var best = BestSingle(payment, haystack, candidates);
        if (best is null || !string.Equals(best.Type, ReconciliationMatch.Exact, StringComparison.Ordinal))
        {
            best = BestGroup(payment, haystack, candidates, best);
        }

        return best is null ? null : best with { Reasoning = Reason(best) };
    }

    /// <summary>Finds two or three amounts whose sum is the wanted amount.</summary>
    /// <param name="amounts">The amounts, of which only the first twelve are considered.</param>
    /// <param name="wanted">The sum.</param>
    /// <param name="tolerance">The difference that still counts as equal.</param>
    /// <returns>The positions of the amounts found, or <see langword="null"/>.</returns>
    public static IReadOnlyList<int>? SubsetSum(IReadOnlyList<decimal> amounts, decimal wanted, decimal tolerance)
    {
        ArgumentNullException.ThrowIfNull(amounts);
        var count = Math.Min(amounts.Count, MaxGroupedRows);
        for (var i = 0; i < count; i++)
        {
            for (var j = i + 1; j < count; j++)
            {
                if (Math.Abs(amounts[i] + amounts[j] - wanted) <= tolerance)
                {
                    return [i, j];
                }

                for (var k = j + 1; k < count; k++)
                {
                    if (Math.Abs(amounts[i] + amounts[j] + amounts[k] - wanted) <= tolerance)
                    {
                        return [i, j, k];
                    }
                }
            }
        }

        return null;
    }

    /// <summary>Gets how well the words of a name appear in a text.</summary>
    /// <param name="haystack">The lowercase text.</param>
    /// <param name="name">The lowercase name.</param>
    /// <returns>A value from 0 to 1.</returns>
    public static decimal NameSimilarity(string haystack, string name)
    {
        ArgumentNullException.ThrowIfNull(haystack);
        ArgumentNullException.ThrowIfNull(name);
        var tokens = NonWord.Split(name).Where(t => t.Length >= MinTokenLength).ToList();
        if (tokens.Count == 0)
        {
            return 0m;
        }

        var hits = tokens.Count(t => haystack.Contains(t, StringComparison.Ordinal));
        var fuzzy = Math.Min(SimilarText.Percent(haystack, name) / 100.0, 1.0) * 0.6;
        return (decimal)Math.Max((double)hits / tokens.Count, fuzzy);
    }

    private static decimal AmountSignal(decimal paid, decimal open) =>
        Math.Abs(open - paid) <= AmountTolerance ? 1m : Underpaid(paid, open);

    private static decimal Underpaid(decimal paid, decimal open) => paid < open ? 0.4m : 0m;

    private static ReconciliationMatch? BestSingle(IncomingPayment payment, string haystack, IReadOnlyList<OpenInvoice> candidates)
    {
        ReconciliationMatch? best = null;
        var paymentVector = LocalHashEmbedder.Vectorize(haystack);
        foreach (var invoice in candidates)
        {
            var name = invoice.CustomerName.ToLowerInvariant();
            var signals = new Dictionary<string, decimal>(StringComparer.Ordinal)
            {
                ["amount"] = AmountSignal(payment.Amount, invoice.Open),
                ["reference"] = invoice.Number.Length > 0 && haystack.Contains(invoice.Number.ToLowerInvariant(), StringComparison.Ordinal) ? 1m : 0m,
                ["name"] = name.Length == 0 ? 0m : NameSimilarity(haystack, name),
                ["semantic"] = (decimal)Math.Max(0.0, Math.Min(1.0, VectorMath.Cosine(paymentVector, LocalHashEmbedder.Vectorize(name + " " + invoice.Number)))),
                ["date"] = Math.Abs(payment.BookingDate.DayNumber - invoice.Date.DayNumber) <= DateWindowDays ? 1m : 0m,
            };
            var score = (0.45m * signals["amount"]) + (0.3m * signals["reference"]) + (0.12m * signals["name"]) + (0.08m * signals["semantic"]) + (0.05m * signals["date"]);

            // Neither the amount nor the reference fits: not a candidate, whatever the name says.
            if (signals["amount"] < 1m && signals["reference"] < 1m && score < 0.5m)
            {
                continue;
            }

            if (best is null || score > best.Score)
            {
                var type = signals["amount"] >= 1m ? ReconciliationMatch.Exact : ReconciliationMatch.Partial;
                var rounded = signals.ToDictionary(s => s.Key, s => Math.Round(s.Value, 2, MidpointRounding.AwayFromZero), StringComparer.Ordinal);
                best = new ReconciliationMatch([invoice.Id], type, Math.Round(Math.Min(score, 1m), 2, MidpointRounding.AwayFromZero), invoice.Open, rounded, string.Empty);
            }
        }

        return best;
    }

    private static ReconciliationMatch? BestGroup(IncomingPayment payment, string haystack, IReadOnlyList<OpenInvoice> candidates, ReconciliationMatch? current)
    {
        var best = current;
        foreach (var customer in candidates.GroupBy(i => i.ContactId))
        {
            var rows = customer.ToList();
            if (SubsetSum([.. rows.Select(r => r.Open)], payment.Amount, AmountTolerance) is not { } chosen)
            {
                continue;
            }

            var group = chosen.Select(index => rows[index]).ToList();
            var referenced = group.Exists(r => haystack.Contains(r.Number.ToLowerInvariant(), StringComparison.Ordinal));
            var score = referenced ? 0.93m : 0.7m;
            if (best is null || score > best.Score)
            {
                var signals = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["amount"] = 1m, ["reference"] = referenced ? 1m : 0m };
                best = new ReconciliationMatch([.. group.Select(r => r.Id)], ReconciliationMatch.Grouped, score, Math.Round(group.Sum(r => r.Open), 2, MidpointRounding.AwayFromZero), signals, string.Empty);
            }
        }

        return best;
    }

    private static string Reason(ReconciliationMatch match) => match.Type switch
    {
        ReconciliationMatch.Exact => "The amount equals the open amount of the invoice" + (match.Signals["reference"] >= 1m ? " and the payment text names the invoice number." : "."),
        ReconciliationMatch.Grouped => "The amount equals the sum of " + match.InvoiceIds.Count.ToString(CultureInfo.InvariantCulture) + " open invoices of the same customer (grouped payment).",
        _ => "The payment is lower than the open amount of the invoice (partial payment).",
    };
}
