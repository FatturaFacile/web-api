// <copyright file="GetMaintenanceSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Reads the maintenance totals of an asset.</summary>
/// <param name="AssetId">The asset.</param>
public sealed record GetMaintenanceSummaryQuery(Guid AssetId) : IQuery<MaintenanceSummaryDto>;
