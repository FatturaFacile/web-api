// <copyright file="CrmLossReasonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>A loss reason of the catalog.</summary>
public sealed class CrmLossReasonDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the translations.</summary>
    public IReadOnlyDictionary<string, string>? Translations { get; set; } = null;

    /// <summary>Gets or sets a value indicating whether the record has the "requires competitor" flag.</summary>
    public bool RequiresCompetitor { get; set; }

    /// <summary>Gets or sets the sequence.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets a value indicating whether the record has the "is active" flag.</summary>
    public bool IsActive { get; set; }
}
