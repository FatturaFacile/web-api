// <copyright file="ListPosTerminalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Lists the tills by code.</summary>
/// <param name="ActiveOnly">Only the tills in use.</param>
public sealed record ListPosTerminalsQuery(bool ActiveOnly) : IRequest<IReadOnlyList<PosTerminalDto>>;
