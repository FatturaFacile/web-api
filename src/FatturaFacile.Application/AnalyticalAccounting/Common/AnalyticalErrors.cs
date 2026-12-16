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

    private static FieldRuleViolationException Request(string code, string message) => new(code, "request", message);
}
