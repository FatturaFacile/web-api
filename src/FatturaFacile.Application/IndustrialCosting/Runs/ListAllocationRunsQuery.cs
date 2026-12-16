// <copyright file="ListAllocationRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Lists the runs, the latest first.</summary>
/// <param name="Grid">The paging.</param>
/// <param name="Year">The year filter.</param>
/// <param name="Month">The month filter.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListAllocationRunsQuery(GridRequest Grid, int? Year, int? Month, string? Status) : IQuery<GridResult<AllocationRunDto>>;
