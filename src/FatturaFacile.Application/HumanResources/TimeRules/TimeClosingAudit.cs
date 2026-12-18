// <copyright file="TimeClosingAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Writes the closings and reopenings of the months to the tamper-evident history of the working time.</summary>
/// <param name="history">The history.</param>
/// <param name="actors">The actors.</param>
public sealed class TimeClosingAudit(TimeHistory history, TimeActors actors)
{
    private const string EntityType = "TimePeriodClosing";

    /// <summary>Records that a month was closed.</summary>
    /// <param name="closing">The closing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ClosedAsync(TimePeriodClosing closing, CancellationToken cancellationToken) => AppendAsync(closing, "Closed", reason: null, cancellationToken);

    /// <summary>Records that a month was reopened.</summary>
    /// <param name="closing">The closing.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReopenedAsync(TimePeriodClosing closing, string reason, CancellationToken cancellationToken) => AppendAsync(closing, "Reopened", reason, cancellationToken);

    private Task AppendAsync(TimePeriodClosing closing, string action, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(closing);
        var after = new Dictionary<string, object?>(StringComparer.Ordinal) { ["year"] = closing.Year, ["month"] = closing.Month, ["status"] = closing.Status };
        return history.AppendAsync(new TimeAuditDraft(actors.RequireUserId(), EntityType, closing.Id, action, Before: null, after, reason), cancellationToken);
    }
}
