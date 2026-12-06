// <copyright file="DimensionKind.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Dimensions;

/// <summary>
/// The kind of analysis dimension: both kinds share the same fields and the same rules.
/// </summary>
public enum DimensionKind
{
    /// <summary>
    /// A cost center.
    /// </summary>
    CostCenter = 0,

    /// <summary>
    /// A profit center.
    /// </summary>
    ProfitCenter = 1,
}
