// <copyright file="NomadismMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// A movement and its accompanying document.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="DocumentNumber">The document number.</param>
/// <param name="Kind">The kind.</param>
/// <param name="OriginApiaryId">The origin apiary.</param>
/// <param name="DestinationApiaryId">The destination apiary.</param>
/// <param name="DestinationLabel">The destination outside the registry.</param>
/// <param name="DestinationRegistryCode">The destination registry code.</param>
/// <param name="Counterpart">The counterpart.</param>
/// <param name="TargetFlora">The target flora.</param>
/// <param name="Subject">What is moved.</param>
/// <param name="Quantity">The number of units.</param>
/// <param name="VehiclePlate">The vehicle plate.</param>
/// <param name="DepartureDate">The departure date.</param>
/// <param name="ArrivalDate">The arrival date.</param>
/// <param name="ReturnDate">The return date.</param>
/// <param name="Status">The status.</param>
/// <param name="Notes">Free notes.</param>
public sealed record NomadismMovementDto(
    Guid Id,
    string DocumentNumber,
    string Kind,
    Guid OriginApiaryId,
    Guid? DestinationApiaryId,
    string? DestinationLabel,
    string? DestinationRegistryCode,
    string? Counterpart,
    string? TargetFlora,
    string Subject,
    int Quantity,
    string? VehiclePlate,
    DateOnly DepartureDate,
    DateOnly? ArrivalDate,
    DateOnly? ReturnDate,
    string Status,
    string? Notes);
