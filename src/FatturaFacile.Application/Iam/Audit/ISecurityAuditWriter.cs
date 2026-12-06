// <copyright file="ISecurityAuditWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Audit;

/// <summary>
/// Appends events to the tamper-evident security audit trail. The entry joins the unit of work of the caller.
/// </summary>
public interface ISecurityAuditWriter
{
    /// <summary>
    /// Appends an event.
    /// </summary>
    /// <param name="record">The event.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entry was added to the unit of work.</returns>
    public Task RecordAsync(SecurityAuditRecord record, CancellationToken cancellationToken);
}
