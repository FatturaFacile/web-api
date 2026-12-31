// <copyright file="ListTaxSwissSchedulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Lists the Swiss installment plans.</summary>
/// <param name="Grid">The grid query.</param>
/// <param name="TaxYear">Only this tax year.</param>
/// <param name="AuthorityLevel">Only this authority.</param>
/// <param name="CantonCode">Only this canton.</param>
public sealed record ListTaxSwissSchedulesQuery(GridRequest Grid, int? TaxYear, string? AuthorityLevel, string? CantonCode) : IQuery<GridResult<TaxSwissScheduleDto>>;
