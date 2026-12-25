// <copyright file="GetDssMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Reads the profitability matrix of a dimension.</summary>
/// <param name="Filter">The global filter.</param>
/// <param name="Dimension">The dimension; customer when absent.</param>
/// <param name="Limit">The most rows returned.</param>
public sealed record GetDssMatrixQuery(DssFilterInput Filter, string? Dimension, int? Limit) : IQuery<DssMatrixDto>;
