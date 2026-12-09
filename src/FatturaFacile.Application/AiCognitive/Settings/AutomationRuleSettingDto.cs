// <copyright file="AutomationRuleSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Settings;

/// <summary>
/// The effective automation policy of a workflow in the settings: the rule of the tenant or the safe default.
/// </summary>
/// <param name="Workflow">The workflow.</param>
/// <param name="IsEnabled">True when the workflow is switched on.</param>
/// <param name="AutoApproveEnabled">True when a confident proposal is executed without a person.</param>
/// <param name="AutoApproveMinConfidence">The confidence from which a proposal is executed without a person.</param>
/// <param name="MaxAutoAmount">The amount below which a proposal is executed without a person.</param>
/// <param name="DataClassification">The classification of the data of the workflow.</param>
/// <param name="PreferredProvider">The provider the workflow prefers.</param>
/// <param name="Configured">True when the tenant stored a rule for the workflow.</param>
public sealed record AutomationRuleSettingDto(
    string Workflow,
    bool IsEnabled,
    bool AutoApproveEnabled,
    decimal AutoApproveMinConfidence,
    decimal? MaxAutoAmount,
    string DataClassification,
    string? PreferredProvider,
    bool Configured);
