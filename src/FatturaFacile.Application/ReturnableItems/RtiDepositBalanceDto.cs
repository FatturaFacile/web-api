// <copyright file="RtiDepositBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The deposits charged, refunded, kept and still open.</summary>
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
