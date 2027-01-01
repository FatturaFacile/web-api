// <copyright file="CrmStageRef.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>The stage of a deal.</summary>
public sealed class CrmStageRef
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the record has the "is won" flag.</summary>
    public bool IsWon { get; set; }

    /// <summary>Gets or sets a value indicating whether the record has the "is lost" flag.</summary>
    public bool IsLost { get; set; }

    /// <summary>Gets or sets the default probability.</summary>
    public decimal DefaultProbability { get; set; }
}
