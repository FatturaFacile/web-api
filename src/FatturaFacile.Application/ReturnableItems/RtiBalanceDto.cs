// <copyright file="RtiBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>What a counterparty holds of a container type.</summary>
public sealed record RtiBalanceDto(
    Guid Id,
    string CounterpartyType,
    Guid CounterpartyId,
    Guid RtiContainerTypeId,
    decimal QuantityInCustody,
    int SerializedUnitsCount,
    decimal OverdueQuantity,
    decimal AccruedUnbilledDemurrage,
    DateOnly? LastMovementAt,
    DateTime? LastStatementSentAt)
{
    /// <summary>The view of a balance.</summary>
    /// <param name="b">The b.</param>
    /// <returns>The result.</returns>
    public static RtiBalanceDto From(RtiCustodyBalance b)
    {
        ArgumentNullException.ThrowIfNull(b);
        return new(b.Id, b.CounterpartyType, b.CounterpartyId, b.ContainerTypeId, b.QuantityInCustody, b.SerializedUnitsCount, b.OverdueQuantity, b.AccruedUnbilledDemurrage, b.LastMovementOn, b.LastStatementSentAt);
    }
}
