// <copyright file="ListBatchesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>Lists the dispatch batches, newest first.</summary>
/// <param name="Grid">The paging and sorting of the grid.</param>
public sealed record ListBatchesQuery(GridRequest Grid) : IQuery<GridResult<BatchDto>>;
