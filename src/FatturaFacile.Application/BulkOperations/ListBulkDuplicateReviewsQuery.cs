// <copyright file="ListBulkDuplicateReviewsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Lists the parked rows of an operation.</summary>
/// <param name="Id">The operation.</param>
public sealed record ListBulkDuplicateReviewsQuery(Guid Id) : IRequest<IReadOnlyList<BulkDuplicateReviewDto>>;
