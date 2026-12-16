// <copyright file="BudgetAuditTrail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.Common;

/// <summary>Adds entries to the audit trail of the budgets; the caller saves them.</summary>
/// <param name="events">The events.</param>
/// <param name="actor">The current user.</param>
public sealed class BudgetAuditTrail(IRepository<BudgetAuditEvent> events, ICurrentUserService actor)
{
    /// <summary>Records what was done to a version.</summary>
    /// <param name="versionId">The version.</param>
    /// <param name="action">The action.</param>
    /// <param name="details">The status change, comment and payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task RecordAsync(Guid versionId, string action, BudgetAuditDetails details, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(details);
        return events.AddAsync(
            new BudgetAuditEvent
            {
                SubjectType = BudgetAuditSubjects.Version,
                SubjectId = versionId,
                Action = action,
                FromStatus = details.FromStatus,
                ToStatus = details.ToStatus,
                UserId = actor.UserId,
                Comment = details.Comment,
                PayloadJson = details.Payload is null ? null : JsonSerializer.Serialize(details.Payload),
            },
            cancellationToken);
    }
}
