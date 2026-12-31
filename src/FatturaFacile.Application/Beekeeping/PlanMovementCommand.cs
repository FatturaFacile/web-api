// <copyright file="PlanMovementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Plans a movement and numbers its accompanying document.
/// </summary>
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
/// <param name="ReturnDate">The return date.</param>
/// <param name="Notes">Free notes.</param>
public sealed record PlanMovementCommand(
    string? Kind,
    Guid? OriginApiaryId,
    Guid? DestinationApiaryId,
    string? DestinationLabel,
    string? DestinationRegistryCode,
    string? Counterpart,
    string? TargetFlora,
    string? Subject,
    int? Quantity,
    string? VehiclePlate,
    DateOnly? DepartureDate,
    DateOnly? ReturnDate,
    string? Notes) : ICommand<NomadismMovementDto>;
