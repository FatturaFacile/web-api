// <copyright file="CrmPipelineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>A sales pipeline.</summary>
public sealed class CrmPipelineDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the business line.</summary>
    public string? BusinessLine { get; set; }

    /// <summary>Gets or sets the market.</summary>
    public string? Market { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the translations.</summary>
    public IReadOnlyDictionary<string, string>? Translations { get; set; } = null;

    /// <summary>Gets or sets the sequence.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets a value indicating whether the record has the "is default" flag.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Gets or sets a value indicating whether the record has the "is active" flag.</summary>
    public bool IsActive { get; set; }

    /// <summary>Gets or sets the opportunities count.</summary>
    public int OpportunitiesCount { get; set; }

    /// <summary>Gets or sets the stages.</summary>
    public IReadOnlyList<CrmStageDto>? Stages { get; set; } = null;
}
