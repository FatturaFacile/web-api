// <copyright file="GetBondedReferenceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The codes of the module.
/// </summary>
public sealed record GetBondedReferenceQuery : IRequest<BondedReferenceDto>;
