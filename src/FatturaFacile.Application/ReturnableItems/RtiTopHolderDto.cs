// <copyright file="RtiTopHolderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One of the largest holders.</summary>
public sealed record RtiTopHolderDto(string CounterpartyType, Guid CounterpartyId, string CounterpartyName, decimal Quantity, decimal OverdueQuantity);
