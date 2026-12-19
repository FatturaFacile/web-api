// <copyright file="RecruitingConfigurationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The careers page, the retention and the pipeline configuration of a company.</summary>
public sealed record RecruitingConfigurationDto
{
    /// <summary>Gets the careers page settings.</summary>
    public CareersConfigurationDto Careers { get; init; } = new();

    /// <summary>Gets the retention settings.</summary>
    public RetentionConfigurationDto Retention { get; init; } = new();

    /// <summary>Gets the pipeline settings.</summary>
    public PipelineConfigurationDto Pipeline { get; init; } = new();
}
