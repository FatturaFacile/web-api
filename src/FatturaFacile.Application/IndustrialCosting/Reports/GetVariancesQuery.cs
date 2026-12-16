// <copyright file="GetVariancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Reports;

/// <summary>Gets the variances of a run.</summary>
/// <param name="RunId">The run, or <see langword="null"/> for the latest of the period.</param>
/// <param name="Year">The year filter.</param>
/// <param name="Month">The month filter.</param>
public sealed record GetVariancesQuery(Guid? RunId, int? Year, int? Month) : IQuery<VarianceReportDto>;
