// <copyright file="ClosePosSessionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Closes a shift with the blind count of the drawer.</summary>
/// <param name="CountedClosingCash">The counted cash.</param>
/// <param name="Denominations">The notes and coins it comes from.</param>
/// <param name="Notes">The closing notes.</param>
public sealed record ClosePosSessionCommand(decimal? CountedClosingCash, IReadOnlyList<PosDenominationInput>? Denominations, string? Notes) : IRequest<PosCloseResultDto>
{
    /// <summary>Gets the shift, taken from the route.</summary>
    [JsonIgnore]
    public Guid SessionId { get; init; }
}
