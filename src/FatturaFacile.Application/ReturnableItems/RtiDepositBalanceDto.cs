// <copyright file="RtiDepositBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The deposits charged, refunded, kept and still open.</summary>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="RtiContainerTypeId">The rti container type identifier.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ChargedQuantity">The charged quantity.</param>
/// <param name="ChargedAmount">The charged amount.</param>
/// <param name="RefundedQuantity">The refunded quantity.</param>
/// <param name="RefundedAmount">The refunded amount.</param>
/// <param name="ForfeitedQuantity">The forfeited quantity.</param>
/// <param name="ForfeitedAmount">The forfeited amount.</param>
/// <param name="OpenQuantity">The open quantity.</param>
/// <param name="OpenAmount">The open amount.</param>
public sealed record RtiDepositBalanceDto(
    string CounterpartyType,
    Guid CounterpartyId,
    Guid RtiContainerTypeId,
    string Currency,
    decimal ChargedQuantity,
    decimal ChargedAmount,
    decimal RefundedQuantity,
    decimal RefundedAmount,
    decimal ForfeitedQuantity,
    decimal ForfeitedAmount,
    decimal OpenQuantity,
    decimal OpenAmount);
