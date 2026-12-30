// <copyright file="DeadlineService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Peremptory deadlines of the acts, computed from the legal date of delivery, and the traffic light of their messages.
/// </summary>
/// <param name="deadlines">The deadlines.</param>
/// <param name="messages">The messages.</param>
/// <param name="clock">The clock.</param>
public sealed class DeadlineService(IRepository<LegalDeadline> deadlines, IRepository<CertifiedMessage> messages, IDateTimeProvider clock)
{
    /// <summary>The message shows its most urgent open deadline: the worst traffic light and the nearest date.</summary>
    /// <param name="message">The message.</param>
    /// <param name="open">Its open deadlines.</param>
    public static void Apply(CertifiedMessage message, IReadOnlyCollection<LegalDeadline> open)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(open);
        message.UrgencyLevel = open.OrderBy(d => UrgencyLevels.Rank(d.UrgencyLevel)).ThenBy(d => d.DueAt).FirstOrDefault()?.UrgencyLevel;
        message.NextDueAt = open.Count == 0 ? null : open.Min(d => d.DueAt);
    }

    /// <summary>Adds the deadlines of the terms of an act to the unit of work.</summary>
    /// <param name="message">The new message.</param>
    /// <param name="clauses">The terms.</param>
    /// <param name="deliveredAt">The legal date of delivery, UTC.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CreateAsync(CertifiedMessage message, IReadOnlyList<DeadlineClause> clauses, DateTime deliveredAt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(clauses);
        return CreateCoreAsync(message, clauses, deliveredAt, cancellationToken);
    }

    /// <summary>Recomputes the traffic light of the open deadlines and of their messages (the days pass).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RefreshAsync(CancellationToken cancellationToken)
    {
        var open = await deadlines.ListAsync(d => d.Status == CertifiedMailVocabulary.DeadlineOpen, cancellationToken).ConfigureAwait(false);
        var changed = new HashSet<Guid>();
        foreach (var deadline in open)
        {
            var level = UrgencyLevels.Classify(clock.UtcNow, deadline.DueAt, deadline.IsImmediate, resolved: false);
            if (!string.Equals(level, deadline.UrgencyLevel, StringComparison.Ordinal))
            {
                deadline.UrgencyLevel = level;
                deadlines.Update(deadline);
                _ = changed.Add(deadline.MessageId);
            }
        }

        foreach (var id in changed)
        {
            if (await messages.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } message)
            {
                Apply(message, open.Where(d => d.MessageId == id).ToList());
            }
        }
    }

    private async Task CreateCoreAsync(CertifiedMessage message, IReadOnlyList<DeadlineClause> clauses, DateTime deliveredAt, CancellationToken cancellationToken)
    {
        var created = new List<LegalDeadline>(clauses.Count);
        foreach (var clause in clauses)
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById(string.Equals(clause.Jurisdiction, CertifiedMailVocabulary.Switzerland, StringComparison.Ordinal) ? "Europe/Zurich" : "Europe/Rome");
            var notifiedOn = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(deliveredAt, DateTimeKind.Utc), zone));
            var computation = clause.Immediate || clause.Value is not { } value
                ? DeadlineCalculator.Immediate(notifiedOn)
                : DeadlineCalculator.Compute(notifiedOn, value, clause.Unit, clause.Jurisdiction);
            var dueAt = computation.DueDate.ToDateTime(new TimeOnly(23, 59, 59), DateTimeKind.Utc);
            var deadline = new LegalDeadline
            {
                MessageId = message.Id,
                ClauseExcerpt = clause.Excerpt,
                RuleCode = clause.RuleCode,
                OffsetValue = clause.Value,
                OffsetUnit = clause.Unit,
                StartDate = computation.StartDate,
                RawDueDate = computation.RawDueDate,
                CalendarJurisdiction = clause.Jurisdiction,
                DueAt = dueAt,
                CalendarAdjusted = computation.CalendarAdjusted,
                IsImmediate = clause.Immediate,
                UrgencyLevel = UrgencyLevels.Classify(clock.UtcNow, dueAt, clause.Immediate, resolved: false),
            };
            await deadlines.AddAsync(deadline, cancellationToken).ConfigureAwait(false);
            created.Add(deadline);
        }

        Apply(message, created);
    }
}
