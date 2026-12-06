// <copyright file="ListSbcRecordsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext;

/// <summary>
/// Lists the records of a sales bounded context resource of the active tenant with the grid protocol.
/// </summary>
/// <typeparam name="TDto">The response type.</typeparam>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListSbcRecordsQuery<TDto>(GridRequest Grid) : IQuery<GridResult<TDto>>;
