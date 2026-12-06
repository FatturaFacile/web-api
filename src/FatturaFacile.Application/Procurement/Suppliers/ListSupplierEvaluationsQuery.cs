// <copyright file="ListSupplierEvaluationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Lists the evaluations of the suppliers, the latest period first ("GET /procurement/evaluations").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="SupplierId">Keeps the evaluations of one supplier (an unparsable value is <see cref="Guid.Empty"/>, which matches none).</param>
public sealed record ListSupplierEvaluationsQuery(GridRequest Grid, Guid? SupplierId) : IQuery<GridResult<SupplierEvaluationDto>>;
