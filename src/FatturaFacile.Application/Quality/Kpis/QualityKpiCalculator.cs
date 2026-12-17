// <copyright file="QualityKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>
/// The quality indicators. Ages count whole days from the detection date; an action is on time when it was completed on or
/// before its due date.
/// </summary>
public static class QualityKpiCalculator
{
    private static readonly (string Label, int From, int To)[] AgeBuckets =
        [("0-30", 0, 30), ("31-60", 31, 60), ("61-90", 61, 90), ("90+", 91, int.MaxValue)];

    /// <summary>Summarizes the open non-conformities.</summary>
    /// <param name="open">The open non-conformities.</param>
    /// <param name="today">The reference date.</param>
    /// <returns>The summary.</returns>
    public static QualityOpenNonconformitiesDto Nonconformities(IReadOnlyCollection<QualityNonconformity> open, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(open);
        int[] ages = [.. open.Select(n => Math.Max(0, today.DayNumber - n.DetectedAt.DayNumber))];
        return new QualityOpenNonconformitiesDto
        {
            Total = open.Count,
            ByAge = AgeBuckets.ToDictionary(b => b.Label, b => ages.Count(a => a >= b.From && a <= b.To), StringComparer.Ordinal),
            BySource = Count(QualityVocabulary.Sources, open.Select(n => n.Source)),
            BySeverity = Count(QualityVocabulary.Severities, open.Select(n => n.Severity)),
            ByStatus = Count(QualityVocabulary.OpenStatuses, open.Select(n => n.Status)),
            Overdue = open.Count(n => n.DueDate < today),
            OldestDays = ages.Length == 0 ? null : ages.Max(),
        };
    }

    /// <summary>Summarizes the actions.</summary>
    /// <param name="actions">Every action.</param>
    /// <param name="today">The reference date.</param>
    /// <returns>The summary.</returns>
    public static QualityCapaKpiDto Capa(IReadOnlyCollection<QualityCapaAction> actions, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(actions);
        var live = actions.Where(a => !string.Equals(a.Status, QualityVocabulary.Cancelled, StringComparison.Ordinal)).ToList();
        var open = live.Where(a => QualityVocabulary.PendingActionStatuses.Contains(a.Status, StringComparer.Ordinal)).ToList();
        var completed = live.Except(open).ToList();
        var onTime = completed.Count(a => a.CompletedAt is { } done && DateOnly.FromDateTime(done) <= a.DueDate);
        var overdue = open.Count(a => a.DueDate < today);
        var measured = completed.Count + overdue;
        return new QualityCapaKpiDto
        {
            Total = live.Count,
            Open = open.Count,
            Overdue = overdue,
            Completed = completed.Count,
            CompletedOnTime = onTime,
            CompletedLate = completed.Count - onTime,
            OnTimeRate = measured == 0 ? null : Math.Round(onTime * 100m / measured, 1, MidpointRounding.AwayFromZero),
            Ineffective = completed.Count(a => string.Equals(a.Status, QualityVocabulary.Ineffective, StringComparison.Ordinal)),
        };
    }

    /// <summary>Summarizes the effectiveness checks.</summary>
    /// <param name="actions">Every action.</param>
    /// <param name="today">The reference date.</param>
    /// <returns>The summary.</returns>
    public static QualityEffectivenessKpiDto Effectiveness(IReadOnlyCollection<QualityCapaAction> actions, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(actions);
        var waiting = actions.Where(a => string.Equals(a.Status, QualityVocabulary.Completed, StringComparison.Ordinal)).ToList();
        var horizon = today.AddDays(30);
        return new QualityEffectivenessKpiDto
        {
            Pending = waiting.Count,
            Overdue = waiting.Count(a => a.EffectivenessCheckDueDate < today),
            Upcoming30Days = waiting.Count(a => a.EffectivenessCheckDueDate >= today && a.EffectivenessCheckDueDate <= horizon),
            Unscheduled = waiting.Count(a => a.EffectivenessCheckDueDate is null),
            NotEffective = actions.Count(a => string.Equals(a.Status, QualityVocabulary.Ineffective, StringComparison.Ordinal)),
            Effective = actions.Count(a => string.Equals(a.Status, QualityVocabulary.Verified, StringComparison.Ordinal)),
        };
    }

    private static Dictionary<string, int> Count(IReadOnlyList<string> keys, IEnumerable<string> values)
    {
        var counts = keys.ToDictionary(k => k, _ => 0, StringComparer.Ordinal);
        foreach (var value in values)
        {
            counts[value] = counts.GetValueOrDefault(value) + 1;
        }

        return counts;
    }
}
