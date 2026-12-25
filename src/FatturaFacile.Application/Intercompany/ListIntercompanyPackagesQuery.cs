// <copyright file="ListIntercompanyPackagesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Lists the packages of a run, the latest first.
/// </summary>
/// <param name="RunId">The consolidation run.</param>
public sealed record ListIntercompanyPackagesQuery(Guid RunId) : IRequest<IReadOnlyList<IntercompanyPackageDto>>;
