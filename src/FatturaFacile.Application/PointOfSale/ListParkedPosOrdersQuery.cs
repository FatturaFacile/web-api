// <copyright file="ListParkedPosOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Lists the parked carts of a shift, oldest first.</summary>
/// <param name="SessionId">The shift.</param>
public sealed record ListParkedPosOrdersQuery(Guid SessionId) : IRequest<IReadOnlyList<PosOrderDto>>;
