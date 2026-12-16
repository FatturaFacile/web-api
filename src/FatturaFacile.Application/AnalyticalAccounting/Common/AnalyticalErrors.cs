// <copyright file="AnalyticalErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>The business errors of the analytical accounting module (the Laravel domain exceptions, turned into a 422 on "request").</summary>
public static class AnalyticalErrors
{
    /// <summary>The cost or profit center does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CenterNotFound() =>
        new("analytical_center_not_found", "The center was not found.", parameters: null);

    /// <summary>The derivation rule does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException RuleNotFound() =>
        new("analytical_rule_not_found", "The derivation rule was not found.", parameters: null);

    /// <summary>A center was made its own parent.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OwnParent() =>
        Request("analytical_center_own_parent", "A center cannot be its own parent.");

    /// <summary>The parent center does not exist.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ParentMissing() =>
        Request("analytical_center_parent_missing", "The parent center does not exist.");

    /// <summary>The move would make a center a descendant of itself.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException Cycle() =>
        Request("analytical_center_cycle", "Moving the center under one of its descendants would create a cycle.");

    /// <summary>The tree would get too deep.</summary>
    /// <param name="maxDepth">The deepest level allowed.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException TooDeep(int maxDepth) =>
        Request("analytical_center_too_deep", "The center tree cannot be deeper than " + maxDepth.ToString(CultureInfo.InvariantCulture) + " levels.");

    /// <summary>A profit center was placed under a cost center.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ProfitUnderCost() =>
        Request("analytical_center_profit_under_cost", "A profit center cannot be placed under a cost center.");

    /// <summary>A center is valid from before its parent.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ValidBeforeParent() =>
        Request("analytical_center_valid_before_parent", "The center cannot be valid before its parent.");

    /// <summary>A center stays valid after its parent.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ValidAfterParent() =>
        Request("analytical_center_valid_after_parent", "The center cannot stay valid after its parent.");

    /// <summary>A center with children cannot be deleted.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException HasChildren() =>
        Request("analytical_center_has_children", "A center with children cannot be deleted.");

    /// <summary>A center referenced by postings, runs or schedules cannot be deleted.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InUse() =>
        Request("analytical_center_in_use", "A center used by analytical postings or apportionment cannot be deleted: deactivate it instead.");

    /// <summary>The analytical entry does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException EntryNotFound() =>
        new("analytical_entry_not_found", "The analytical entry was not found.", parameters: null);

    /// <summary>The allocation driver does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException DriverNotFound() =>
        new("analytical_driver_not_found", "The allocation driver was not found.", parameters: null);

    /// <summary>A manual adjustment was posted in a consolidated period.</summary>
    /// <param name="periodKey">The period ("yyyy-MM").</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PeriodConsolidated(string periodKey) =>
        Request("analytical_period_consolidated", "Period " + periodKey + " is consolidated: reverse its apportionment run before posting manual adjustments.", Parameter("period", periodKey));

    /// <summary>A line has no cost center, profit center or project.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LineTargetRequired() =>
        Request("analytical_line_target_required", "A line needs at least a cost center, a profit center or a project.");

    /// <summary>A line has no valid cost element type.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LineElementRequired() =>
        Request("analytical_line_cost_element_required", "A line needs a valid cost element type.");

    /// <summary>A line points at a center that does not exist.</summary>
    /// <param name="centerId">The center.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PostingCenterMissing(Guid centerId) =>
        Request("analytical_posting_center_missing", "Center " + centerId + " does not exist.", Parameter("center", centerId.ToString()));

    /// <summary>A line points at a center that does not accept postings on the date.</summary>
    /// <param name="code">The code of the center.</param>
    /// <param name="date">The posting date.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PostingCenterInactive(string code, DateOnly date)
    {
        var text = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return Request("analytical_posting_center_inactive", "Center " + code + " is not active on " + text + ".", Parameter("center", code), Parameter("date", text));
    }

    /// <summary>The vectors of a line mix percentages and amounts.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException VectorMixedModes() =>
        Request("analytical_vector_mixed_modes", "Allocation vectors must all use percentages or all use amounts.");

    /// <summary>A vector has neither a percentage nor an amount.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException VectorValueRequired() =>
        Request("analytical_vector_value_required", "Every allocation vector needs a percentage or an amount.");

    /// <summary>The amounts of the vectors do not add up to the line.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException VectorAmountSum() =>
        Request("analytical_vector_amount_sum", "The vector amounts must add up to the line amount.");

    /// <summary>The percentages of the vectors do not add up to 100.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException VectorPercentageSum() =>
        Request("analytical_vector_percentage_sum", "The vector percentages must add up to 100.");

    /// <summary>The entry is already reversed or is a reversal.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AlreadyReversed() =>
        Request("analytical_entry_already_reversed", "The entry is already reversed or is itself a reversal.");

    /// <summary>The entry belongs to an apportionment run and is reversed with it.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ApportionmentEntry() =>
        Request("analytical_entry_apportionment", "Apportionment entries are reversed together with their run.");

    /// <summary>A system driver cannot be deleted.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SystemDriver() =>
        Request("analytical_driver_system_delete", "A system driver cannot be deleted.");

    /// <summary>The apportionment schedule does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ScheduleNotFound() =>
        new("analytical_schedule_not_found", "The apportionment schedule was not found.", parameters: null);

    /// <summary>The apportionment run does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException RunNotFound() =>
        new("analytical_run_not_found", "The apportionment run was not found.", parameters: null);

    /// <summary>Only a preview run can be consolidated.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RunNotPreview() =>
        Request("analytical_run_not_preview", "Only a preview run can be consolidated.");

    /// <summary>Only a consolidated run can be reversed.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RunNotConsolidated() =>
        Request("analytical_run_not_consolidated", "Only a consolidated run can be reversed.");

    /// <summary>The period of the schedule is already consolidated.</summary>
    /// <param name="periodKey">The period ("yyyy-MM").</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RunAlreadyConsolidated(string periodKey) =>
        Request("analytical_run_already_consolidated", "Period " + periodKey + " is already consolidated for this schedule: reverse it first.", Parameter("period", periodKey));

    /// <summary>The run has no allocation to post.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RunNothingToApportion() =>
        Request("analytical_run_nothing_to_apportion", "Nothing to apportion for this period.");

    /// <summary>Two steps of the schedule have the same position.</summary>
    /// <param name="order">The position.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RunDuplicateOrder(int order) =>
        Request("analytical_run_duplicate_order", "Duplicate step order " + order.ToString(CultureInfo.InvariantCulture) + ".", Parameter("order", order.ToString(CultureInfo.InvariantCulture)));

    /// <summary>A center sends in more than one step.</summary>
    /// <param name="center">The center.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RunSenderRepeated(Guid center) =>
        Request("analytical_run_sender_repeated", "Center " + center + " is a sender in more than one step: the cascade would flow back.", Parameter("center", center.ToString()));

    /// <summary>A step sends a center that an earlier step already apportioned.</summary>
    /// <param name="order">The position of the step.</param>
    /// <param name="center">The center.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RunCenterClosed(int order, Guid center) =>
        Request("analytical_run_center_closed", "Step " + order.ToString(CultureInfo.InvariantCulture) + ": center " + center + " was already apportioned by an earlier step.", Parameter("order", order.ToString(CultureInfo.InvariantCulture)), Parameter("center", center.ToString()));

    /// <summary>A fixed percentage targets the sender or a closed center.</summary>
    /// <param name="order">The position of the step.</param>
    /// <param name="center">The center.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RunFixedTargetClosed(int order, Guid center) =>
        Request("analytical_run_fixed_target_closed", "Step " + order.ToString(CultureInfo.InvariantCulture) + ": a fixed percentage targets center " + center + ", which is the sender or already closed.", Parameter("order", order.ToString(CultureInfo.InvariantCulture)), Parameter("center", center.ToString()));

    /// <summary>The fixed percentages of a step do not add up to 100.</summary>
    /// <param name="order">The position of the step.</param>
    /// <param name="sum">The sum.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RunFixedSum(int order, decimal sum) =>
        Request("analytical_run_fixed_sum", "Step " + order.ToString(CultureInfo.InvariantCulture) + ": the fixed percentages must add up to 100.0000, got " + sum.ToString("0.0000", CultureInfo.InvariantCulture) + ".", Parameter("order", order.ToString(CultureInfo.InvariantCulture)), Parameter("sum", sum.ToString("0.0000", CultureInfo.InvariantCulture)));

    private static KeyValuePair<string, object?> Parameter(string name, string value) => new(name, value);

    private static FieldRuleViolationException Request(string code, string message, params KeyValuePair<string, object?>[] parameters) =>
        new(code, "request", message, parameters.Length == 0 ? null : new Dictionary<string, object?>(parameters, StringComparer.Ordinal));
}
