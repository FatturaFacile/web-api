// <copyright file="RtiRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A demurrage rule.</summary>
/// <param name="Id">The identifier.</param>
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
public sealed record RtiRuleDto(
    Guid Id,
    Guid? RtiContainerTypeId,
    string CounterpartyType,
    Guid? CounterpartyId,
    int FreeDays,
    decimal DailyDemurrageRate,
    int GracePeriodDays,
    int? BuyoutThresholdDays,
    decimal? ReplacementUnitPrice,
    string Currency,
    DateOnly? ValidFrom,
    DateOnly? ValidTo,
    bool IsActive)
{
    /// <summary>The view of a rule.</summary>
    /// <param name="r">Row to map.</param>
    /// <returns>The rule.</returns>
    public static RtiRuleDto From(RtiDemurrageRule r)
    {
        ArgumentNullException.ThrowIfNull(r);
        return new(r.Id, r.ContainerTypeId, r.CounterpartyType, r.CounterpartyId, r.FreeDays, r.DailyDemurrageRate, r.GracePeriodDays, r.BuyoutThresholdDays, r.ReplacementUnitPrice, r.Currency, r.ValidFrom, r.ValidTo, r.IsActive);
    }
}
