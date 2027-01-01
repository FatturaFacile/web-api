// <copyright file="RtiTopHolderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One of the largest holders.</summary>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="CounterpartyName">The counterparty name.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="OverdueQuantity">The overdue quantity.</param>
public sealed record RtiTopHolderDto(string CounterpartyType, Guid CounterpartyId, string CounterpartyName, decimal Quantity, decimal OverdueQuantity);
