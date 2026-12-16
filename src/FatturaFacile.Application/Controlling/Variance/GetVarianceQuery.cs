// <copyright file="GetVarianceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>Compares the actuals with the budget, the rolling forecast and the previous year, by one dimension.</summary>
/// <param name="Filter">The query string.</param>
public sealed record GetVarianceQuery(VarianceFilter Filter) : IQuery<VarianceReportDto>;
