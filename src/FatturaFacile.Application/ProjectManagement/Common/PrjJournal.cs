// <copyright file="PrjJournal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Common;

/// <summary>Writes the business audit trail of a project and the entry of the enterprise audit ledger.</summary>
/// <param name="entries">The audit entries of the projects.</param>
/// <param name="ledger">The enterprise audit ledger.</param>
/// <param name="currentUser">The current user.</param>
public sealed class PrjJournal(IRepository<PrjAuditEntry> entries, IAuditLedger ledger, ICurrentUserService currentUser)
{
    private const string LedgerModuleCode = "MODULE_15_PROJECTS";

    /// <summary>Records an event of a project.</summary>
    /// <param name="project">The project.</param>
    /// <param name="eventType">The event.</param>
    /// <param name="description">The description.</param>
    /// <param name="before">The state before.</param>
    /// <param name="after">The state after.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(
        PrjProject project,
        string eventType,
        string description,
        IReadOnlyDictionary<string, object?>? before,
        IReadOnlyDictionary<string, object?>? after,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(description);
        return WriteAsync(project, eventType, description, before, after, cancellationToken);
    }

    private async Task WriteAsync(
        PrjProject project,
        string eventType,
        string description,
        IReadOnlyDictionary<string, object?>? before,
        IReadOnlyDictionary<string, object?>? after,
        CancellationToken cancellationToken)
    {
        var entry = new PrjAuditEntry
        {
            ProjectId = project.Id,
            ActorUserId = currentUser.UserId,
            EventType = eventType,
            Description = description.Length > 1000 ? description[..1000] : description,
            BeforeState = before is null ? null : JsonSerializer.Serialize(before),
            AfterState = after is null ? null : JsonSerializer.Serialize(after),
        };
        entry.AssignCompany(project.CompanyId);
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        await ledger.AppendAsync(new AppendAuditEntry(LedgerModuleCode, eventType, "project", project.Id.ToString("D"), before, after), cancellationToken).ConfigureAwait(false);
    }
}
