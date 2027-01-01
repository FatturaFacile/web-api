// <copyright file="RtiBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>What a counterparty holds of a container type.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="RtiContainerTypeId">The rti container type identifier.</param>
/// <param name="QuantityInCustody">The quantity in custody.</param>
/// <param name="SerializedUnitsCount">The serialized units count.</param>
/// <param name="OverdueQuantity">The overdue quantity.</param>
/// <param name="AccruedUnbilledDemurrage">The accrued unbilled demurrage.</param>
/// <param name="LastMovementAt">The last movement at.</param>
/// <param name="LastStatementSentAt">The last statement sent at.</param>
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
    /// <param name="b">Balance or billing row.</param>
    /// <returns>The balance.</returns>
    public static RtiBalanceDto From(RtiCustodyBalance b)
    {
        ArgumentNullException.ThrowIfNull(b);
        return new(b.Id, b.CounterpartyType, b.CounterpartyId, b.ContainerTypeId, b.QuantityInCustody, b.SerializedUnitsCount, b.OverdueQuantity, b.AccruedUnbilledDemurrage, b.LastMovementOn, b.LastStatementSentAt);
    }
}
