// <copyright file="GetFinancialKpisQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Kpis;

/// <summary>Gets the working capital ratios.</summary>
/// <param name="AsOf">The last snapshot date to consider ("yyyy-MM-dd"), today when absent.</param>
/// <param name="Months">The months of history (1 to 36), 12 when absent.</param>
public sealed record GetFinancialKpisQuery(string? AsOf, string? Months) : IQuery<FinancialKpisDto>;
