// <copyright file="GovControlTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The types of controls.</summary>
public static class GovControlTypes
{
    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = ["preventive", "detective", "corrective"];
}
