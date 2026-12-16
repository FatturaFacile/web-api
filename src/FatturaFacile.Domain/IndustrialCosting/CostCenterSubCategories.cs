// <copyright file="CostCenterSubCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>The functional sub categories of a cost center.</summary>
public static class CostCenterSubCategories
{
    /// <summary>Gets all the sub categories.</summary>
    public static IReadOnlyList<string> All { get; } =
        ["Maintenance", "Quality", "InternalLogistics", "Energy", "InformationTechnology", "Administration", "SalesOverhead", "Production"];
}
