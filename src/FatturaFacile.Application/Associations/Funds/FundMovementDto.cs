// <copyright file="FundMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>A movement of a fund.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="FundProjectId">The fund.</param>
/// <param name="Direction">Inflow or outflow.</param>
/// <param name="Amount">The amount.</param>
/// <param name="MovedOn">The day.</param>
/// <param name="Description">The description.</param>
/// <param name="CreatedAt">The creation instant.</param>
public sealed record FundMovementDto(
    Guid Id,
    Guid FundProjectId,
    string Direction,
    decimal Amount,
    DateOnly MovedOn,
    string Description,
    DateTime? CreatedAt)
{
    /// <summary>Maps a movement.</summary>
    /// <param name="movement">The movement.</param>
    /// <returns>The result.</returns>
    public static FundMovementDto From(AssociationFundMovement movement)
    {
        ArgumentNullException.ThrowIfNull(movement);
        return new FundMovementDto(movement.Id, movement.FundProjectId, movement.Direction, movement.Amount, movement.MovedOn, movement.Description, movement.CreatedAt);
    }
}
