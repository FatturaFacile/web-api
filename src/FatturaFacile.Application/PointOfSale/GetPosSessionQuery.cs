// <copyright file="GetPosSessionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Shows a shift.</summary>
/// <param name="Id">The shift.</param>
public sealed record GetPosSessionQuery(Guid Id) : IRequest<PosSessionDto>;
