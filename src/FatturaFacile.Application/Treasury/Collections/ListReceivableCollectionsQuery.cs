// <copyright file="ListReceivableCollectionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>Lists the collections, the latest due date first.</summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="Status">The status, or <see langword="null"/>.</param>
/// <param name="CustomerId">The customer, or <see langword="null"/>.</param>
public sealed record ListReceivableCollectionsQuery(GridRequest Grid, string? Status, Guid? CustomerId) : IQuery<GridResult<ReceivableCollectionDto>>;
