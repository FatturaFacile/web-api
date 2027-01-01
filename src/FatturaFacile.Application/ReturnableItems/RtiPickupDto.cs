// <copyright file="RtiPickupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A pickup request.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="RequestNumber">The request number.</param>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="CounterpartyName">The counterparty name.</param>
/// <param name="RequestedPickupDate">The requested pickup date.</param>
/// <param name="PreferredTimeWindow">The preferred time window.</param>
/// <param name="Status">The status.</param>
/// <param name="Items">The items.</param>
/// <param name="Notes">The notes.</param>
/// <param name="RouteReference">The route reference.</param>
/// <param name="ScheduledFor">The scheduled for.</param>
/// <param name="CompletedAt">The completed at.</param>
/// <param name="RequestedVia">The requested via.</param>
public sealed record RtiPickupDto(
    Guid Id,
    string RequestNumber,
    string CounterpartyType,
    Guid CounterpartyId,
    string? CounterpartyName,
    DateOnly RequestedPickupDate,
    string? PreferredTimeWindow,
    string Status,
    IReadOnlyList<RtiPickupItemDto> Items,
    string? Notes,
    string? RouteReference,
    DateOnly? ScheduledFor,
    DateTime? CompletedAt,
    string RequestedVia);
