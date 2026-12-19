// <copyright file="PipelineStageSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The switches and the labels of one stage of the recruiting pipeline.</summary>
public sealed record PipelineStageSettingDto
{
    /// <summary>Gets the stage.</summary>
    public string Stage { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the stage is on.</summary>
    public bool Enabled { get; init; }

    /// <summary>Gets a value indicating whether the stage sends an e-mail to the candidate on its own.</summary>
    public bool AutoEmail { get; init; }

    /// <summary>Gets the label of the stage in every locale.</summary>
    public IReadOnlyDictionary<string, string> Labels { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
