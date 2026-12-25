// <copyright file="DssDecomposition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Both bridges and their summary.</summary>
/// <param name="EbitdaBridge">The EBITDA bridge.</param>
/// <param name="RevenueBridge">The revenue bridge.</param>
/// <param name="Summary">The summary.</param>
public sealed record DssDecomposition(
    IReadOnlyList<DssBridgeStepDto> EbitdaBridge,
    IReadOnlyList<DssBridgeStepDto> RevenueBridge,
    IReadOnlyDictionary<string, decimal> Summary);
