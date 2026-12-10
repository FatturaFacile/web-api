// <copyright file="InventoryCountErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The rule violations of the count workflow (the legacy "StockRuleViolation" and the count policy denials), each with the code the
/// translations are keyed by.
/// </summary>
public static class InventoryCountErrors
{
    /// <summary>
    /// The code of an action the user or the status of the count does not allow.
    /// </summary>
    public const string ActionDenied = "inventory_count_action_denied";

    /// <summary>
    /// The code of a line of another session.
    /// </summary>
    public const string LineForeign = "inventory_count_line_foreign";

    /// <summary>
    /// The code of recount lines that do not all belong to the session.
    /// </summary>
    public const string RecountLinesForeign = "inventory_count_recount_lines_foreign";

    /// <summary>
    /// The code of a recount asked on a line that was not counted.
    /// </summary>
    public const string RecountUncounted = "inventory_count_recount_uncounted";

    /// <summary>
    /// The code of differences submitted while lines wait for a recount.
    /// </summary>
    public const string RecountPending = "inventory_count_recount_pending";

    /// <summary>
    /// The code of differences submitted when nothing was counted.
    /// </summary>
    public const string NothingCounted = "inventory_count_nothing_counted";

    /// <summary>
    /// The code of a count that does not wait for a multi-level approval.
    /// </summary>
    public const string NotAwaitingApproval = "inventory_count_not_awaiting_approval";

    /// <summary>
    /// The code of a level the count does not need.
    /// </summary>
    public const string LevelNotNeeded = "inventory_count_level_not_needed";

    /// <summary>
    /// The code of a level that was already decided.
    /// </summary>
    public const string LevelDecided = "inventory_count_level_decided";

    /// <summary>
    /// The code of a level decided before the lower one.
    /// </summary>
    public const string LowerLevelPending = "inventory_count_lower_level_pending";

    /// <summary>
    /// The code of an approval by whoever submitted the differences.
    /// </summary>
    public const string SubmitterCannotApprove = "inventory_count_submitter_cannot_approve";

    /// <summary>
    /// The code of an approval by someone who already decided another level.
    /// </summary>
    public const string LevelsNeedDifferentPeople = "inventory_count_levels_need_different_people";

    /// <summary>
    /// The code of an adjustment decided through the approval levels of its count.
    /// </summary>
    public const string AdjustmentManagedByCount = "inventory_adjustment_managed_by_count";

    /// <summary>
    /// Builds the denial of an action.
    /// </summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException Denied() => new(ActionDenied, "This action is unauthorized.");

    /// <summary>
    /// Builds the violation of a line of another session.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException ForeignLine() => new(LineForeign, "The count line does not belong to this count session.");

    /// <summary>
    /// Builds the violation of recount lines of another session.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException ForeignRecountLines() => new(RecountLinesForeign, "Every line to recount must belong to this count session.");

    /// <summary>
    /// Builds the violation of a recount asked on an uncounted line.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException UncountedLine() => new(RecountUncounted, "Only counted lines can be sent back for a recount.");

    /// <summary>
    /// Builds the violation of differences submitted while lines wait for a recount.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException PendingRecount() => new(RecountPending, "Lines are waiting for a recount: count them again before approving the differences.");

    /// <summary>
    /// Builds the violation of differences submitted when nothing was counted.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException NoCounts() => new(NothingCounted, "Nothing was counted in this session.");

    /// <summary>
    /// Builds the violation of a count that does not wait for a multi-level approval.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException NotWaiting() => new(NotAwaitingApproval, "This count is not waiting for a multi-level approval.");

    /// <summary>
    /// Builds the violation of a level the count does not need.
    /// </summary>
    /// <param name="level">The level.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException UnneededLevel(int level) =>
        new(
            LevelNotNeeded,
            string.Format(CultureInfo.InvariantCulture, "This count does not need an approval at level {0}.", level),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["level"] = level.ToString(CultureInfo.InvariantCulture) });

    /// <summary>
    /// Builds the violation of a level that was already decided.
    /// </summary>
    /// <param name="level">The level.</param>
    /// <param name="status">The decision.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException AlreadyDecided(int level, string status) =>
        new(
            LevelDecided,
            string.Format(CultureInfo.InvariantCulture, "Level {0} was already decided ({1}).", level, status),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["level"] = level.ToString(CultureInfo.InvariantCulture), ["status"] = status });

    /// <summary>
    /// Builds the violation of a level decided before the lower one.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException LowerLevelFirst() => new(LowerLevelPending, "The lower approval level must be approved first.");

    /// <summary>
    /// Builds the segregation of duties violation of the submitter.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException SubmitterApproving() =>
        new(SubmitterCannotApprove, "Segregation of duties: whoever submitted the differences cannot approve them.");

    /// <summary>
    /// Builds the segregation of duties violation of an approver deciding two levels.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException SamePersonTwice() =>
        new(LevelsNeedDifferentPeople, "Segregation of duties: each approval level needs a different person.");

    /// <summary>
    /// Builds the violation of an adjustment decided outside the approval levels of its count.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException ManagedByCount() =>
        new(AdjustmentManagedByCount, "This adjustment is decided through the approval levels of its count.");
}
