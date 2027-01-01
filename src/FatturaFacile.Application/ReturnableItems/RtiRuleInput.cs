// <copyright file="RtiRuleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The fields of a demurrage rule; an absent field keeps its value.</summary>
public sealed record RtiRuleInput(
    Guid? RtiContainerTypeId = null,
    string? CounterpartyType = null,
    Guid? CounterpartyId = null,
    int? FreeDays = null,
    decimal? DailyDemurrageRate = null,
    int? GracePeriodDays = null,
    int? BuyoutThresholdDays = null,
    decimal? ReplacementUnitPrice = null,
    string? Currency = null,
    DateOnly? ValidFrom = null,
    DateOnly? ValidTo = null,
    bool? IsActive = null);
