// <copyright file="RtiStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The custody statement of a counterparty.</summary>
public sealed record RtiStatementDto(
    string CounterpartyType,
    Guid CounterpartyId,
    string CounterpartyName,
    string? CounterpartyEmail,
    DateOnly AsOf,
    IReadOnlyList<RtiStatementLineDto> Lines,
    IReadOnlyDictionary<string, decimal> Aging,
    decimal TotalQuantity,
    decimal OverdueQuantity,
    IReadOnlyDictionary<string, decimal> Accrued);
