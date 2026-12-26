// <copyright file="BiErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The refusals of the business intelligence endpoints.</summary>
public static class BiErrors
{
    /// <summary>The dashboard does not exist in the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException DashboardNotFound() => new("bi_dashboard_not_found", "Dashboard not found.", parameters: null);

    /// <summary>The widget does not exist in the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException WidgetNotFound() => new("bi_widget_not_found", "Widget not found.", parameters: null);

    /// <summary>The saved query does not exist in the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException SavedQueryNotFound() => new("bi_saved_query_not_found", "Saved query not found.", parameters: null);

    /// <summary>The share does not exist in the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ShareNotFound() => new("bi_share_not_found", "Share not found.", parameters: null);

    /// <summary>The caller cannot open, change or share the record.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException AccessDenied() => new("bi_access_denied", "You do not have access to this item.");

    /// <summary>The member a record is shared with does not belong to the company.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ShareNotMember() =>
        new("bi_share_not_member", "user_id", "The user is not a member of this company.");

    /// <summary>A record cannot be shared with its owner.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ShareWithOwner() => new("bi_share_owner", "user_id", "The owner already has full access.");

    /// <summary>A rectangle leaves the grid.</summary>
    /// <param name="field">The field of the request.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException GridBounds(string field) =>
        new("bi_widget_grid_bounds", field, "The widget must stay inside the 12 columns of the grid.");

    /// <summary>Two rectangles share a cell.</summary>
    /// <param name="field">The field of the request.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException Overlap(string field) =>
        new("bi_widget_overlap", field, "The widget overlaps another widget of the dashboard.");

    /// <summary>A layout names a widget of another dashboard.</summary>
    /// <param name="field">The field of the request.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException NotInDashboard(string field) =>
        new("bi_widget_not_in_dashboard", field, "This widget does not belong to the dashboard.");

    /// <summary>The calculated measure does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CalculatedMeasureNotFound() => new("bi_calculated_measure_not_found", "Calculated measure not found.", parameters: null);

    /// <summary>The key is used by another measure or dimension of the dataset.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MeasureKeyTaken() =>
        new("bi_measure_key_taken", "key", "This key is already used on the dataset.");

    /// <summary>The formula cannot be parsed or names no measure.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException FormulaInvalid() =>
        new("bi_formula_invalid", "formula", "The formula is not valid: use measures, numbers, + - * / and parentheses.");

    /// <summary>The formula names a measure the dataset does not have.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException FormulaUnknownMeasure() =>
        new("bi_formula_unknown_measure", "formula", "The formula names a measure the dataset does not have.");

    /// <summary>The snapshot does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException SnapshotNotFound() =>
        new("bi_snapshot_not_found", "Snapshot not found.", parameters: null);

    /// <summary>A widget with two sources.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WidgetSourceConflict() =>
        new("bi_widget_source_conflict", "saved_query_id", "Choose a saved query or a specification of its own, not both.");

    /// <summary>A widget without a source.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WidgetSourceRequired(string field) =>
        new("bi_widget_source_required", field, "Choose a saved query, or a dataset with a specification.");

    /// <summary>The dashboard is full.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WidgetLimit() =>
        new("bi_widget_limit", "layout", "A dashboard can have at most 30 widgets.");

    /// <summary>A drill path or step that does not fit.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DrillPathInvalid(string field) =>
        new("bi_drill_invalid", field, "The drill-down does not follow the drill path of the widget.");

    /// <summary>A dashboard snapshot cannot be compared.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException SnapshotNotComparable() =>
        new("bi_snapshot_not_comparable", "id", "Only snapshots of saved queries can be compared.");

    /// <summary>A failed snapshot cannot be compared.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException SnapshotFailed() =>
        new("bi_snapshot_failed", "id", "This snapshot holds no figures to compare.");

    /// <summary>The dimensions of the query changed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException SnapshotDefinitionChanged() =>
        new("bi_snapshot_definition_changed", "id", "The query groups differently than when the snapshot was taken.");
}
