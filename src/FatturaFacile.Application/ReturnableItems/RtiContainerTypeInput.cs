// <copyright file="RtiContainerTypeInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The fields of a container type; an absent field keeps its value.</summary>
public sealed record RtiContainerTypeInput(
    string? Code = null,
    string? Name = null,
    string? Description = null,
    string? Category = null,
    string? TrackingMode = null,
    string? PoolProvider = null,
    decimal? TareWeightKg = null,
    decimal? CapacityLiters = null,
    string? DimensionsCm = null,
    decimal? ReplacementValue = null,
    decimal? DepositAmount = null,
    string? Currency = null,
    int? DefaultFreeDays = null,
    decimal? DefaultDailyDemurrageRate = null,
    string? BillingCycle = null,
    bool? RequiresSanitationOnReturn = null,
    int? MaxUsesBeforeSanitation = null,
    bool? RequiresPeriodicInspection = null,
    int? InspectionIntervalMonths = null,
    bool? IsActive = null);
