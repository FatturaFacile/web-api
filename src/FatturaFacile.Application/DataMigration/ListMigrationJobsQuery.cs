// <copyright file="ListMigrationJobsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Lists the jobs, newest first.</summary>
/// <param name="Grid">The paging, sorting and filters.</param>
/// <param name="Status">The status.</param>
/// <param name="SourceSystem">The source system.</param>
/// <param name="LegalEntityId">The company.</param>
public sealed record ListMigrationJobsQuery(GridRequest Grid, string? Status, string? SourceSystem, Guid? LegalEntityId) : IRequest<GridResult<MigrationJobDto>>;
