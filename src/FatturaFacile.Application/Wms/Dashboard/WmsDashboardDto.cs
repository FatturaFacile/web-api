// <copyright file="WmsDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The live WMS dashboard (Laravel "WmsDashboardService::summary").
/// </summary>
/// <param name="StockAlerts">The stock alerts.</param>
/// <param name="InboundQueue">The inbound queue.</param>
/// <param name="OutboundQueue">The outbound queue.</param>
/// <param name="DockBays">The dock doors.</param>
/// <param name="Period">The period measured.</param>
/// <param name="Throughput">The tasks completed in the period.</param>
/// <param name="OpenTasks">The open tasks.</param>
/// <param name="PickShortRatePercent">The share of pick tasks closed short, two decimals; null without closed pick tasks.</param>
/// <param name="DockUtilization">The utilization of the dock doors.</param>
/// <param name="PendingRecommendations">The slotting recommendations waiting for a decision.</param>
/// <param name="OpenWaves">The planned or released waves.</param>
/// <param name="OpenCrossDocks">The cross dock orders not completed yet.</param>
public sealed record WmsDashboardDto(
    StockAlertsDto StockAlerts,
    InboundQueueDto InboundQueue,
    OutboundQueueDto OutboundQueue,
    DockBaysDto DockBays,
    DashboardPeriodDto Period,
    ThroughputDto Throughput,
    OpenTasksDto OpenTasks,
    string? PickShortRatePercent,
    DockUtilizationDto DockUtilization,
    int PendingRecommendations,
    int OpenWaves,
    int OpenCrossDocks);
