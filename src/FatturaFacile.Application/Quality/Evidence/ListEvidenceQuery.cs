// <copyright file="ListEvidenceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Lists the evidence of a non-conformity.</summary>
/// <param name="NonconformityId">The non-conformity.</param>
public sealed record ListEvidenceQuery(Guid NonconformityId) : IRequest<IReadOnlyList<EvidenceDto>>;
