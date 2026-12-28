// <copyright file="GetPosTerminalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Shows a till.</summary>
/// <param name="Id">The till.</param>
public sealed record GetPosTerminalQuery(Guid Id) : IRequest<PosTerminalDto>;
