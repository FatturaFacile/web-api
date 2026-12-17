// <copyright file="DossierRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Keeps the history of the dossiers and the audit trail of their access; the caller saves.</summary>
/// <param name="history">The dossier history.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="access">The dossier access.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
public sealed class DossierRecorder(IRepository<DossierHistoryEntry> history, ICurrentUserService currentUser, DossierAccess access, HrAudit audit, TimeProvider clock)
{
    /// <summary>Adds an entry to the dossier history and to the audit trail, protecting the snapshots.</summary>
    /// <param name="entry">The entry, without recording data.</param>
    /// <param name="action">The audit action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(DossierHistoryEntry entry, string action, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return RecordCoreAsync(entry, action, cancellationToken);
    }

    /// <summary>Writes an audit entry about an employee.</summary>
    /// <param name="action">The action.</param>
    /// <param name="resourceType">The resource type.</param>
    /// <param name="resourceId">The resource.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendAsync(string action, string resourceType, Guid resourceId, Guid employeeId, CancellationToken cancellationToken) =>
        audit.AppendAsync(action, resourceType, resourceId, new Dictionary<string, object?>(StringComparer.Ordinal) { ["employee_id"] = employeeId }, cancellationToken);

    /// <summary>Logs the access to personal data.</summary>
    /// <param name="subject">The employee identifier, or "*" for a list.</param>
    /// <param name="action">The kind of access.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReadAsync(string subject, string action, CancellationToken cancellationToken) => audit.ReadAsync(subject, action, cancellationToken);

    private async Task RecordCoreAsync(DossierHistoryEntry entry, string action, CancellationToken cancellationToken)
    {
        entry.RecordedAt = clock.GetUtcNow().UtcDateTime;
        entry.RecordedByUserId = currentUser.UserId;
        entry.PreviousSnapshot = access.Protect(entry.PreviousSnapshot);
        entry.NewSnapshot = access.Protect(entry.NewSnapshot);
        await history.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        await AppendAsync(action, nameof(Employee), entry.EmployeeId, entry.EmployeeId, cancellationToken).ConfigureAwait(false);
    }
}
