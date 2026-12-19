// <copyright file="UpdateRecruitingConfigurationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Changes the careers page, the retention and the pipeline stages of the company; what is not sent stays as it is.</summary>
public sealed record UpdateRecruitingConfigurationCommand : ICommand<RecruitingConfigurationDto>, ITransactionalRequest
{
    /// <summary>Gets the careers page settings.</summary>
    public Optional<CareersSettingsInput?> Careers { get; init; }

    /// <summary>Gets the months an application is kept by default (6 or 12).</summary>
    public Optional<int?> RetentionMonths { get; init; }

    /// <summary>Gets the stages to change.</summary>
    public Optional<IReadOnlyList<PipelineStageInput>?> PipelineStages { get; init; }
}
