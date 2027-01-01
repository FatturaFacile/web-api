// <copyright file="RtiStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The custody statement of a counterparty.</summary>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="CounterpartyName">The counterparty name.</param>
/// <param name="CounterpartyEmail">The counterparty email.</param>
/// <param name="AsOf">The as of.</param>
/// <param name="Lines">The lines.</param>
/// <param name="Aging">The aging.</param>
/// <param name="TotalQuantity">The total quantity.</param>
/// <param name="OverdueQuantity">The overdue quantity.</param>
/// <param name="Accrued">The accrued.</param>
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
