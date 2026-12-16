// <copyright file="RevalueResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>The outcome of a batch revaluation: the number of positions revalued and the overview after it.</summary>
public sealed record RevalueResultDto : SecuritiesOverviewDto
{
    /// <summary>Gets the number of positions that were revalued.</summary>
    public int Revalued { get; init; }
}
