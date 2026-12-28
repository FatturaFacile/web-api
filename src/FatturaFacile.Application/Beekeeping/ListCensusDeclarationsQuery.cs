// <copyright file="ListCensusDeclarationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Lists the census declarations, the newest year first.
/// </summary>
public sealed record ListCensusDeclarationsQuery : IRequest<IReadOnlyList<CensusDeclarationDto>>;
