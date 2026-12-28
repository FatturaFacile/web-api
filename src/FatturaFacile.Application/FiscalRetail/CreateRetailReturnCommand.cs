// <copyright file="CreateRetailReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Gives back some of the goods of a till sale.</summary>
/// <param name="PosSessionId">The open session that settles the return.</param>
/// <param name="Lines">The lines and quantities.</param>
/// <param name="RefundMethod">How the value goes back.</param>
/// <param name="Reason">Why.</param>
/// <param name="Exchange">An exchange ticket, which is not supported and is refused.</param>
public sealed record CreateRetailReturnCommand(
    Guid? PosSessionId,
    IReadOnlyList<RetailReturnLineInput>? Lines,
    string? RefundMethod,
    string? Reason,
    JsonElement? Exchange = null) : IRequest<RetailReturnDto>
{
    /// <summary>Gets the sale, taken from the route.</summary>
    [JsonIgnore]
    public Guid PosSaleId { get; init; }
}
