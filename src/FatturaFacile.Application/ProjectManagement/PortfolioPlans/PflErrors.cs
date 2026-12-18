// <copyright file="PflErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The rule violations of the project portfolio.</summary>
public static class PflErrors
{
    /// <summary>The WBS node does not exist in the project.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NodeNotFound() => new("pfl_node_not_found", "WBS node not found.", parameters: null);

    /// <summary>The link does not exist in the project.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException DependencyNotFound() => new("pfl_dependency_not_found", "Task dependency not found.", parameters: null);

    /// <summary>The end date of a node is before its start date.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NodeEndBeforeStart() =>
        new("pfl_node_end_before_start", "end_date", "The end date must be a date after or equal to the start date.");

    /// <summary>The project does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ProjectNotFound() => new("pfl_project_not_found", "Project not found.", parameters: null);

    /// <summary>The template does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException TemplateNotFound() => new("pfl_template_not_found", "Project template not found.", parameters: null);

    /// <summary>The baseline does not exist in the project.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException BaselineNotFound() => new("pfl_baseline_not_found", "Baseline not found.", parameters: null);

    /// <summary>The project would end before it starts.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EndBeforeStart() =>
        new("pfl_end_before_start", "target_end_date", "The target end date must be a date after or equal to the start date.");

    /// <summary>The links of the project form a loop.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DependencyCycle() =>
        new("pfl_dependency_cycle", "predecessor_node_id", "Cycle detected in project task dependencies.");
}
