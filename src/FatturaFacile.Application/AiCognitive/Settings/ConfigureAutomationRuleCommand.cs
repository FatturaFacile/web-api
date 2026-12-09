// <copyright file="ConfigureAutomationRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Settings;

/// <summary>
/// Sets the zero-click policy of a workflow (Laravel "ConfigureAutomationRuleCommand"): auto-execute when the confidence is at or
/// above the threshold and the amount below the limit, otherwise the item waits in the review workbench.
/// </summary>
/// <param name="Workflow">The workflow.</param>
public sealed record ConfigureAutomationRuleCommand(string Workflow) : ICommand<AutomationRuleDto>, ITransactionalRequest
{
    /// <summary>Gets a value indicating whether the workflow is switched on (required).</summary>
    public Optional<bool?> IsEnabled { get; init; }

    /// <summary>Gets a value indicating whether a confident proposal is executed without a person (required).</summary>
    public Optional<bool?> AutoApproveEnabled { get; init; }

    /// <summary>Gets the confidence from which a proposal is executed without a person, from 0.5 to 1 (required).</summary>
    public Optional<decimal?> AutoApproveMinConfidence { get; init; }

    /// <summary>Gets the amount below which a proposal is executed without a person.</summary>
    public Optional<decimal?> MaxAutoAmount { get; init; }

    /// <summary>Gets the classification of the data of the workflow (required).</summary>
    public Optional<string?> DataClassification { get; init; }

    /// <summary>Gets the provider the workflow prefers.</summary>
    public Optional<string?> PreferredProvider { get; init; }
}
