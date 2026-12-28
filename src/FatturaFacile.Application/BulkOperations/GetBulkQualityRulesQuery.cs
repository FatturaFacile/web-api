// <copyright file="GetBulkQualityRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Reads the quality rules of an entity.</summary>
/// <param name="Entity">The entity key.</param>
public sealed record GetBulkQualityRulesQuery(string? Entity) : IRequest<BulkQualityRulesDto>;
