// <copyright file="ListReportAuditLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// Lists the delivery history and the audit trail of the scheduled reports: all of the company for an owner or administrator,
/// the own ones for everybody else.
/// </summary>
/// <param name="DeliveriesPage">The page of deliveries (15 per page), from 1.</param>
/// <param name="AuditPage">The page of audit entries (20 per page), from 1.</param>
public sealed record ListReportAuditLogsQuery(int DeliveriesPage, int AuditPage) : IQuery<ReportAuditLogsDto>;
