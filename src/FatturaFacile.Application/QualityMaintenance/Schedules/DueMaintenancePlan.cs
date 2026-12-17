// <copyright file="DueMaintenancePlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.QualityMaintenance.Schedules;

/// <summary>A plan that is due.</summary>
/// <param name="Plan">The plan.</param>
/// <param name="ByTime">Whether its date is reached; otherwise only its meter is.</param>
public sealed record DueMaintenancePlan(MaintenancePlan Plan, bool ByTime);
