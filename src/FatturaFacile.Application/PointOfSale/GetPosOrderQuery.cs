// <copyright file="GetPosOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Gets an order.</summary>
/// <param name="Id">The order.</param>
public sealed record GetPosOrderQuery(Guid Id) : IRequest<PosOrderDto>;
