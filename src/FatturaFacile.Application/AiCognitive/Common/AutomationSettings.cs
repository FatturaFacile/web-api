// <copyright file="AutomationSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// The effective policy of a tenant for one workflow: its own rule, or the safe default where it set none.
/// </summary>
/// <param name="Workflow">The workflow.</param>
/// <param name="Enabled">True when the workflow is switched on.</param>
/// <param name="AutoApprove">True when a confident proposal is executed without a person.</param>
/// <param name="MinConfidence">The confidence from which a proposal is executed without a person.</param>
/// <param name="MaxAmount">The amount below which a proposal is executed without a person, if limited.</param>
/// <param name="Classification">The classification of the data of the workflow.</param>
/// <param name="PreferredProvider">The provider the workflow prefers.</param>
/// <param name="Configured">True when the tenant stored a rule for the workflow.</param>
public sealed record AutomationSettings(
    string Workflow,
    bool Enabled,
    bool AutoApprove,
    decimal MinConfidence,
    decimal? MaxAmount,
    string Classification,
    string? PreferredProvider,
    bool Configured);
