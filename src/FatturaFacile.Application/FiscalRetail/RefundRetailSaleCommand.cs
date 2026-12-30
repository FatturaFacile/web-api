// <copyright file="RefundRetailSaleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Gives back everything of a sale that earlier returns left.</summary>
/// <param name="PosSessionId">The open session that settles the refund.</param>
/// <param name="RefundMethod">How the value goes back.</param>
/// <param name="Reason">Why.</param>
public sealed record RefundRetailSaleCommand(Guid? PosSessionId, string? RefundMethod, string? Reason) : IRequest<RetailReturnDto>
{
    /// <summary>Gets the sale, taken from the route.</summary>
    [JsonIgnore]
    public Guid PosSaleId { get; init; }
}
