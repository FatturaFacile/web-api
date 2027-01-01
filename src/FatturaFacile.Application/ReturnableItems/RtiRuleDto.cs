// <copyright file="RtiRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A demurrage rule.</summary>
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
    /// <param name="r">The r.</param>
    /// <returns>The result.</returns>
    public static RtiRuleDto From(RtiDemurrageRule r)
    {
        ArgumentNullException.ThrowIfNull(r);
        return new(r.Id, r.ContainerTypeId, r.CounterpartyType, r.CounterpartyId, r.FreeDays, r.DailyDemurrageRate, r.GracePeriodDays, r.BuyoutThresholdDays, r.ReplacementUnitPrice, r.Currency, r.ValidFrom, r.ValidTo, r.IsActive);
    }
}
