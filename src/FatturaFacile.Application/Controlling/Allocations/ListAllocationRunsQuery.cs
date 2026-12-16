// <copyright file="ListAllocationRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Lists the allocation runs, the latest month first, a page at a time.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListAllocationRunsQuery(GridRequest Grid) : IQuery<GridResult<AllocationRunDto>>;
