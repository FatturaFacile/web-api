// <copyright file="CostCenterCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>The classes of a cost center of the BAB.</summary>
public static class CostCenterCategories
{
    /// <summary>Direct production: it keeps its costs and feeds the work in progress.</summary>
    public const string ProductionDirect = "ProductionDirect";

    /// <summary>Auxiliary service: its costs are passed on.</summary>
    public const string AuxiliaryService = "AuxiliaryService";

    /// <summary>Structure overhead: its costs are passed on.</summary>
    public const string StructureOverhead = "StructureOverhead";

    /// <summary>Gets all the classes.</summary>
    public static IReadOnlyList<string> All { get; } = [ProductionDirect, AuxiliaryService, StructureOverhead];
}
