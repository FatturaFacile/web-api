// <copyright file="ListTaxVstRefundClaimsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Lists the refund claims, latest due date first.</summary>
/// <param name="Grid">The grid query.</param>
/// <param name="Status">Only this status.</param>
/// <param name="TaxYear">Only this year.</param>
public sealed record ListTaxVstRefundClaimsQuery(GridRequest Grid, string? Status, int? TaxYear) : IQuery<GridResult<TaxVstRefundClaimDto>>;
