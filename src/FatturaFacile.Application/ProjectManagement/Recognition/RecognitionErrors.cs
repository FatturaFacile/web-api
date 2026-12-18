// <copyright file="RecognitionErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProjectManagement.Recognition;

/// <summary>The rule violations of the revenue recognition and of the work in progress valuation of a project.</summary>
public static class RecognitionErrors
{
    /// <summary>The project is closed or cancelled.</summary>
    /// <param name="number">The project number.</param>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static ConflictException ProjectClosed(string number, string status) =>
        new("prj_revenue_project_closed", $"Project {number} is {status}: revenue is no longer recognised.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["status"] = status });

    /// <summary>The project has no recognition method.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NoMethod() =>
        new("prj_revenue_no_method", "project", "The project has no revenue recognition method: its revenue is the invoiced one.");

    /// <summary>A percentage can only be stated with the percentage of completion.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PercentageOnlyPoc() =>
        new("prj_revenue_percentage_only_poc", "override_completion_percentage", "A completion percentage can only be stated with the percentage of completion method.");

    /// <summary>Cost to cost needs a budget.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BudgetRequired() =>
        new("prj_revenue_budget_required", "project", "Cost to cost recognition needs an approved budget to estimate the total cost.");

    /// <summary>The date was recognised already.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException AlreadyRecognisedForDate() => new("prj_revenue_already_recognised_for_date", "Revenue was already recognised for this date.");

    /// <summary>A later date was recognised already.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException AlreadyRecognisedLater() =>
        new("prj_revenue_already_recognised_later", "Revenue was already recognised for a later date: runs must follow the order of the dates.");

    /// <summary>The accounting date is in the future.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DateInFuture() =>
        new("prj_revenue_date_in_future", "accounting_period_date", "The accounting period date must be a date before or equal to today.");

    /// <summary>The valuation method is unknown.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException UnknownWipMethod() =>
        new("prj_wip_unknown_method", "valuation_method", "Unknown work in progress valuation method.");

    /// <summary>The project has no recognition method, so the work in progress cannot be valued.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WipMethodRequired() =>
        new("prj_wip_method_required", "project", "The project has no revenue recognition method: set it before valuing the work in progress.");

    /// <summary>The valuation method does not fit the recognition method of the project.</summary>
    /// <param name="method">The recognition method of the project.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WipMethodMismatch(string method) =>
        new("prj_wip_method_mismatch", "valuation_method", $"The project already uses the {method} method: the chosen method is not compatible.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["method"] = method });

    /// <summary>The milestones have no value.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException MilestonesWithoutValue() =>
        new("prj_wip_milestones_without_value", "valuation_method", "The milestones of the project have no value: the progress cannot be valued.");

    /// <summary>The project of the request does not exist.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WipProjectInvalid() => new("prj_wip_project_invalid", "project_id", "The selected project id is invalid.");
}
