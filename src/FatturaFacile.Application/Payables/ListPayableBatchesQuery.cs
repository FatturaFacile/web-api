// <copyright file="ListPayableBatchesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lists the payment batches, the latest first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The raw filters.</param>
public sealed record ListPayableBatchesQuery(GridRequest Grid, PayableBatchesFilter Filter) : IQuery<GridResult<PayableBatchDto>>;
