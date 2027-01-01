// <copyright file="RtiContainerTypeInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The fields of a container type; an absent field keeps its value.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Category">The category.</param>
/// <param name="TrackingMode">The tracking mode.</param>
/// <param name="PoolProvider">The pool provider.</param>
/// <param name="TareWeightKg">The tare weight kg.</param>
/// <param name="CapacityLiters">The capacity liters.</param>
/// <param name="DimensionsCm">The dimensions cm.</param>
/// <param name="ReplacementValue">The replacement value.</param>
/// <param name="DepositAmount">The deposit amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="DefaultFreeDays">The default free days.</param>
/// <param name="DefaultDailyDemurrageRate">The default daily demurrage rate.</param>
/// <param name="BillingCycle">The billing cycle.</param>
/// <param name="RequiresSanitationOnReturn">The requires sanitation on return.</param>
/// <param name="MaxUsesBeforeSanitation">The max uses before sanitation.</param>
/// <param name="RequiresPeriodicInspection">The requires periodic inspection.</param>
/// <param name="InspectionIntervalMonths">The inspection interval months.</param>
/// <param name="IsActive">The is active.</param>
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
