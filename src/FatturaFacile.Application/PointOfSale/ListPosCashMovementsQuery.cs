// <copyright file="ListPosCashMovementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The drawer movements of a shift, oldest first.</summary>
/// <param name="SessionId">The shift.</param>
public sealed record ListPosCashMovementsQuery(Guid SessionId) : IRequest<IReadOnlyList<PosCashMovementDto>>;
