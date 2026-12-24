// <copyright file="ListTaxVstDeclarationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Lists the declarations, latest due date first.</summary>
/// <param name="Grid">The grid query.</param>
/// <param name="Status">Only this status.</param>
/// <param name="TaxYear">Only this year.</param>
public sealed record ListTaxVstDeclarationsQuery(GridRequest Grid, string? Status, int? TaxYear) : IQuery<GridResult<TaxVstDeclarationDto>>;
