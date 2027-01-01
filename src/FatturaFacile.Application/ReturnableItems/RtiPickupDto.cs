// <copyright file="RtiPickupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A pickup request.</summary>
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
