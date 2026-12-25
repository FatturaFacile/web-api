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
}
