// <copyright file="ToleranceEvaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// The outcome of the delivery tolerance check of one order line.
/// </summary>
/// <param name="Status">The status (see "ToleranceStatuses").</param>
/// <param name="VariancePct">The variance of the cumulative quantity from the ordered one, in percent (4 decimals).</param>
public sealed record ToleranceEvaluation(string Status, decimal VariancePct);
