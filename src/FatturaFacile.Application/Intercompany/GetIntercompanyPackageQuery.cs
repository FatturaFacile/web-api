// <copyright file="GetIntercompanyPackageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads a package with its payload.
/// </summary>
/// <param name="Id">The package.</param>
public sealed record GetIntercompanyPackageQuery(Guid Id) : IRequest<IntercompanyPackageDto>;
