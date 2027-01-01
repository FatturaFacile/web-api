// <copyright file="CrmTerritoryCriteria.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>What an account must be to belong to a territory; an empty condition accepts every account.</summary>
public sealed class CrmTerritoryCriteria
{
    /// <summary>Gets or sets the accepted countries.</summary>
    public IReadOnlyList<string>? Countries { get; set; }

    /// <summary>Gets or sets the accepted industries.</summary>
    public IReadOnlyList<string>? Industries { get; set; }

    /// <summary>Gets or sets the accepted tiers.</summary>
    public IReadOnlyList<string>? Tiers { get; set; }
}
