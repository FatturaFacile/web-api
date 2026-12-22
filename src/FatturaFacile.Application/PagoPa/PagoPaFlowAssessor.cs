// <copyright file="PagoPaFlowAssessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Checks a flow of the settlement: its own figures against its payment lines, each line against the debt position it pays, and, when
/// a bank credit is given, the total against the credit.
/// </summary>
public static class PagoPaFlowAssessor
{
    /// <summary>The outcome code of a payment that was made.</summary>
    public const string PaidOutcome = "0";

    /// <summary>Checks a flow.</summary>
    /// <param name="flow">The flow.</param>
    /// <param name="lines">The payment lines of the flow.</param>
    /// <param name="bankCents">The amount of the bank credit in cents, or <see langword="null"/> when no credit is matched.</param>
    /// <returns>What was found.</returns>
    public static PagoPaFlowAssessment Assess(PagoPaFdrFlow flow, IReadOnlyCollection<PagoPaFdrFlowItem> lines, long? bankCents)
    {
        ArgumentNullException.ThrowIfNull(flow);
        ArgumentNullException.ThrowIfNull(lines);
        List<string> notes = [];
        var paid = lines.Where(l => string.Equals(l.OutcomeCode, PaidOutcome, StringComparison.Ordinal)).Sum(l => l.PaidAmountCents);
        var inner = flow.TotalAmountCents - paid;
        if (inner != 0)
        {
            notes.Add(Text($"The flow states a total of {flow.TotalAmountCents} cents, its payments add up to {paid} cents."));
        }

        if (flow.TotalPaymentsCount != lines.Count)
        {
            notes.Add(Text($"The flow states {flow.TotalPaymentsCount} payments and carries {lines.Count}."));
        }

        var problems = 0;
        foreach (var line in lines.Where(l => !string.Equals(l.MatchStatus, FdrItemMatchStatuses.Matched, StringComparison.Ordinal)).OrderBy(l => l.Iuv, StringComparer.Ordinal))
        {
            problems++;
            notes.Add(string.Equals(line.MatchStatus, FdrItemMatchStatuses.Mismatch, StringComparison.Ordinal)
                ? Text($"The payment {line.Iuv} is not the amount owed.")
                : Text($"The payment {line.Iuv} matches no debt position."));
        }

        var discrepancy = bankCents is { } bank ? bank - flow.TotalAmountCents : inner;
        if (bankCents is not null && discrepancy != 0)
        {
            notes.Add(Text($"The bank credit differs from the flow by {discrepancy} cents."));
        }

        return new PagoPaFlowAssessment(Status(bankCents, discrepancy, inner, problems, notes.Count), discrepancy, notes);
    }

    private static string Status(long? bankCents, long discrepancy, long inner, int problems, int noteCount)
    {
        if (bankCents is null)
        {
            return FdrStatuses.Imported;
        }

        if (discrepancy != 0)
        {
            return FdrStatuses.Discrepancy;
        }

        return inner == 0 && problems == 0 && noteCount == 0 ? FdrStatuses.Reconciled : FdrStatuses.Matched;
    }

    private static string Text(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
