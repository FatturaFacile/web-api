// <copyright file="GetRpUtilizationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Billable utilization (target against actual) by resource, department or cost center over a window.</summary>
/// <param name="Window">The window: from (the start of the month when absent), to (the end of that month when absent) and group_by (resource when absent).</param>
public sealed record GetRpUtilizationQuery(RpWindow Window) : IQuery<RpUtilizationReportDto>;
