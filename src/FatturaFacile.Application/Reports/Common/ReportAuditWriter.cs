// <copyright file="ReportAuditWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Reports.Common;

/// <summary>
/// Adds the entries of the scheduled ERP report audit trail, stamped with the client address and software of the request.
/// The caller saves the unit of work.
/// </summary>
/// <param name="auditLogs">The audit trail.</param>
/// <param name="client">The client of the request.</param>
/// <param name="clock">The clock.</param>
public sealed class ReportAuditWriter(IRepository<ScheduledReportAuditLog> auditLogs, IClientInfo client, IDateTimeProvider clock)
{
    /// <summary>Adds an entry for the active company.</summary>
    /// <param name="entry">What happened.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entry is tracked.</returns>
    public Task RecordAsync(ReportAuditEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        var userAgent = client.UserAgent;
        var log = new ScheduledReportAuditLog(entry.EventType, clock.UtcNow)
        {
            UserId = entry.UserId,
            DeliveryId = entry.DeliveryId,
            RecipientEmail = entry.RecipientEmail,
            PeriodKey = entry.PeriodKey,
            IpAddress = client.IpAddress,
            UserAgent = userAgent is { Length: > ScheduledReportAuditLog.UserAgentMaxLength } ? userAgent[..ScheduledReportAuditLog.UserAgentMaxLength] : userAgent,
            Metadata = entry.Metadata is null ? null : AuditMetadata.From(entry.Metadata),
        };
        return auditLogs.AddAsync(log, cancellationToken);
    }
}
