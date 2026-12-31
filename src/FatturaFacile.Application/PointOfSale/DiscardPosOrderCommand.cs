// <copyright file="DiscardPosOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Discards an open cart.</summary>
/// <param name="Id">The order.</param>
public sealed record DiscardPosOrderCommand(Guid Id) : IRequest;
