// <copyright file="GetRmaSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Queue;

/// <summary>
/// Gets the KPI strip of the workbench ("GET /api/v1/rma-engine/summary"): pending approvals, returns in transit, awaiting inspection and
/// ready for settlement.
/// </summary>
/// <param name="Filter">The filters; the status and the stage are ignored.</param>
public sealed record GetRmaSummaryQuery(RmaQueueFilter Filter) : IQuery<RmaSummaryDto>;
