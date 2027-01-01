// <copyright file="CrmRoutingConditions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>The conditions of a routing rule; an empty condition accepts every lead.</summary>
public sealed class CrmRoutingConditions
{
    /// <summary>Gets or sets the accepted countries.</summary>
    public IReadOnlyList<string>? Countries { get; set; }

    /// <summary>Gets or sets the accepted regions.</summary>
    public IReadOnlyList<string>? Regions { get; set; }

    /// <summary>Gets or sets the accepted product lines.</summary>
    public IReadOnlyList<string>? ProductLines { get; set; }

    /// <summary>Gets or sets the fewest employees.</summary>
    public int? EmployeeMin { get; set; }

    /// <summary>Gets or sets the most employees.</summary>
    public int? EmployeeMax { get; set; }

    /// <summary>Gets or sets the accepted ratings.</summary>
    public IReadOnlyList<string>? Ratings { get; set; }
}
