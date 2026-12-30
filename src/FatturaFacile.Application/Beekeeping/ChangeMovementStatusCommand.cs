// <copyright file="ChangeMovementStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Moves a movement to its next status.
/// </summary>
/// <param name="Id">The movement.</param>
/// <param name="Status">The new status.</param>
/// <param name="ArrivalDate">The arrival date of a completed movement.</param>
public sealed record ChangeMovementStatusCommand(
    Guid Id,
    string? Status,
    DateOnly? ArrivalDate) : ICommand<NomadismMovementDto>;
