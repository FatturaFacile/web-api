// <copyright file="ExpenseAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Writes the history of an expense report.</summary>
/// <param name="logs">The audit entries.</param>
public sealed class ExpenseAudit(IRepository<ExpenseAuditLog> logs)
{
    /// <summary>Adds an entry; the caller saves it.</summary>
    /// <param name="report">The report.</param>
    /// <param name="entry">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task WriteAsync(ExpenseReport report, ExpenseAuditEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(entry);
        return logs.AddAsync(
            new ExpenseAuditLog
            {
                ExpenseReportId = report.Id,
                ExpenseLineId = entry.LineId,
                Action = entry.Action,
                FromStatus = entry.FromStatus,
                ToStatus = entry.ToStatus,
                ActorId = entry.ActorId,
                PayloadJson = entry.Payload is { Count: > 0 } ? JsonSerializer.Serialize(entry.Payload) : null,
            },
            cancellationToken);
    }
}
