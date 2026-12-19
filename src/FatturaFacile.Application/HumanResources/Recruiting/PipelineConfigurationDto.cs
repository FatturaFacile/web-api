// <copyright file="PipelineConfigurationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The stage configuration of the recruiting pipeline.</summary>
public sealed record PipelineConfigurationDto
{
    /// <summary>Gets the seven stages in pipeline order.</summary>
    public IReadOnlyList<PipelineStageSettingDto> Stages { get; init; } = [];
}
