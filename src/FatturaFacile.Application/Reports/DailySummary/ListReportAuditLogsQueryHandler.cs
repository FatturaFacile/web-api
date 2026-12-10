// <copyright file="ListReportAuditLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// Handles <see cref="ListReportAuditLogsQuery"/>.
/// </summary>
/// <param name="deliveries">The deliveries.</param>
/// <param name="auditLogs">The audit trail.</param>
/// <param name="access">The report access.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListReportAuditLogsQueryHandler(
    IRepository<ScheduledReportDelivery> deliveries,
    IRepository<ScheduledReportAuditLog> auditLogs,
    ReportAccess access,
    IQueryExecutor executor) : IRequestHandler<ListReportAuditLogsQuery, ReportAuditLogsDto>
{
    private const int DeliveriesPerPage = 15;
    private const int AuditPerPage = 20;

    /// <inheritdoc/>
    public Task<ReportAuditLogsDto> Handle(ListReportAuditLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ScheduledReportDeliveryDto Present(ScheduledReportDelivery d) =>
        new(d.Id, d.TenantId, d.UserId, d.RecipientEmail, d.Frequency, d.PeriodKey, d.Language, d.IsTest, d.Status, d.MessageId, d.ProviderStatus, d.ErrorMessage, d.QueuedAt, d.SentAt, d.OpenedAt, d.ClickedAt, d.OpenCount, d.ClickCount, d.CreatedAt);

    private static ScheduledReportAuditLogDto Present(ScheduledReportAuditLog l) =>
        new(l.Id, l.TenantId, l.UserId, l.DeliveryId, l.EventType, l.RecipientEmail, l.PeriodKey, l.MessageId, l.ProviderStatus, l.IpAddress, l.Metadata, l.OccurredAt);

    private async Task<ReportAuditLogsDto> HandleCoreAsync(ListReportAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = access.RequireTenant();
        var userId = access.RequireUser();
        var everything = await access.IsAdministratorAsync(userId, cancellationToken).ConfigureAwait(false);

        var deliveryQuery = deliveries.Query().Where(d => d.TenantId == tenantId && (everything || d.UserId == userId));
        var auditQuery = auditLogs.Query().Where(l => l.TenantId == tenantId && (everything || l.UserId == userId));
        var deliveryTotal = await executor.CountAsync(deliveryQuery, cancellationToken).ConfigureAwait(false);
        var auditTotal = await executor.CountAsync(auditQuery, cancellationToken).ConfigureAwait(false);
        var deliveryOrdered = deliveryQuery.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id)
            .Skip((request.DeliveriesPage - 1) * DeliveriesPerPage).Take(DeliveriesPerPage);
        var auditOrdered = auditQuery.OrderByDescending(l => l.OccurredAt).ThenByDescending(l => l.Id)
            .Skip((request.AuditPage - 1) * AuditPerPage).Take(AuditPerPage);
        var deliveryPage = await executor.ToListAsync(deliveryOrdered, cancellationToken).ConfigureAwait(false);
        var auditPage = await executor.ToListAsync(auditOrdered, cancellationToken).ConfigureAwait(false);
        return new ReportAuditLogsDto([.. deliveryPage.Select(Present)], [.. auditPage.Select(Present)], deliveryTotal, auditTotal);
    }
}
