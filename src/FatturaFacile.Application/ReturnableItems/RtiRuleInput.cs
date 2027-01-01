// <copyright file="RtiRuleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The fields of a demurrage rule; an absent field keeps its value.</summary>
/// <param name="RtiContainerTypeId">The rti container type identifier.</param>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="FreeDays">The free days.</param>
/// <param name="DailyDemurrageRate">The daily demurrage rate.</param>
/// <param name="GracePeriodDays">The grace period days.</param>
/// <param name="BuyoutThresholdDays">The buyout threshold days.</param>
/// <param name="ReplacementUnitPrice">The replacement unit price.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ValidFrom">The valid from.</param>
/// <param name="ValidTo">The valid to.</param>
/// <param name="IsActive">The is active.</param>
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
