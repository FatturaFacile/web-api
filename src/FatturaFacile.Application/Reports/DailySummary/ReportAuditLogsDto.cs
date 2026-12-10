// <copyright file="ReportAuditLogsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// A page of the deliveries and a page of the audit trail of the scheduled reports.
/// </summary>
/// <param name="Deliveries">The page of deliveries, newest first.</param>
/// <param name="AuditLogs">The page of audit entries, newest first.</param>
/// <param name="DeliveriesTotal">How many deliveries there are (sent as response metadata, not as data).</param>
/// <param name="AuditTotal">How many audit entries there are (sent as response metadata, not as data).</param>
public sealed record ReportAuditLogsDto(
    IReadOnlyList<ScheduledReportDeliveryDto> Deliveries,
    IReadOnlyList<ScheduledReportAuditLogDto> AuditLogs,
    [property: JsonIgnore] int DeliveriesTotal,
    [property: JsonIgnore] int AuditTotal);
