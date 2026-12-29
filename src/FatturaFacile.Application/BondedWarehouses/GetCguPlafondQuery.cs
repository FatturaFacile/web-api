// <copyright file="GetCguPlafondQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Ceiling, utilized amount and available plafond of every customs warehouse authorization.
/// </summary>
public sealed record GetCguPlafondQuery : IRequest<IReadOnlyList<PlafondDto>>;
