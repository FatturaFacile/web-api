// <copyright file="ListBulkOperationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Lists the operations, newest first.</summary>
/// <param name="Grid">The paging, sorting and filters.</param>
/// <param name="Type">The type.</param>
/// <param name="Status">The status.</param>
/// <param name="EntityType">The entity.</param>
public sealed record ListBulkOperationsQuery(GridRequest Grid, string? Type, string? Status, string? EntityType) : IRequest<GridResult<BulkOperationDto>>;
