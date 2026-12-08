// <copyright file="EbillDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// The KPIs of the monitoring dashboard.
/// </summary>
/// <param name="TotalTransmitted">Everything that reached the network.</param>
/// <param name="AwaitingApproval">Waiting for the debtor.</param>
/// <param name="Approved">Approved.</param>
/// <param name="Rejected">Rejected.</param>
/// <param name="Reconciled">Paid.</param>
/// <param name="Failed">Technically failed.</param>
public sealed record EbillDashboardDto(
    EbillDashboardStage TotalTransmitted,
    EbillDashboardStage AwaitingApproval,
    EbillDashboardStage Approved,
    EbillDashboardStage Rejected,
    EbillDashboardStage Reconciled,
    EbillDashboardStage Failed);
