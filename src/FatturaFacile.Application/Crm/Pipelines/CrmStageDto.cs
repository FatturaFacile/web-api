// <copyright file="CrmStageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>A pipeline stage; position, probability and sla_days repeat sequence, default probability and stale days for the simple stage list.</summary>
public sealed class CrmStageDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the pipeline id.</summary>
    public Guid? PipelineId { get; set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the translations.</summary>
    public IReadOnlyDictionary<string, string>? Translations { get; set; } = null;

    /// <summary>Gets or sets the sequence.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the default probability.</summary>
    public decimal DefaultProbability { get; set; }

    /// <summary>Gets or sets the forecast category.</summary>
    public string ForecastCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the record has the "is won" flag.</summary>
    public bool IsWon { get; set; }

    /// <summary>Gets or sets a value indicating whether the record has the "is lost" flag.</summary>
    public bool IsLost { get; set; }

    /// <summary>Gets or sets a value indicating whether the record has the "is active" flag.</summary>
    public bool IsActive { get; set; }

    /// <summary>Gets or sets the stale days.</summary>
    public int StaleDays { get; set; }

    /// <summary>Gets or sets the position.</summary>
    public int Position { get; set; }

    /// <summary>Gets or sets the probability.</summary>
    public decimal Probability { get; set; }

    /// <summary>Gets or sets the sla days.</summary>
    public int SlaDays { get; set; }

    /// <summary>Gets or sets the repriced opportunities.</summary>
    public int? RepricedOpportunities { get; set; }
}
