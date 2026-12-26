// <copyright file="KpiErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The refusals of the KPI cockpits.</summary>
public static class KpiErrors
{
    /// <summary>The indicator is not in the catalog.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException UnknownKpi() => new("kpi_unknown", "Unknown KPI.", parameters: null);

    /// <summary>The cockpit does not exist or belongs to another member.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException DashboardNotFound() => new("kpi_dashboard_not_found", "Unknown dashboard.", parameters: null);

    /// <summary>The member has no custom cockpit yet.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException NoCustomCockpit() =>
        new("kpi_custom_dashboard_missing", "You have no custom cockpit yet: save a layout to create it.", parameters: null);

    /// <summary>The threshold rule does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException RuleNotFound() => new("kpi_rule_not_found", "Unknown threshold rule.", parameters: null);

    /// <summary>The alert does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException AlertNotFound() => new("kpi_alert_not_found", "Unknown alert.", parameters: null);

    /// <summary>The role of the member does not open the cockpit or indicator.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException AccessDenied() => new("kpi_access_denied", "Your role may not open this KPI.");

    /// <summary>The layout was saved from another place.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException LayoutChanged() =>
        new("kpi_layout_changed", "expected_version", "The cockpit was changed elsewhere: reload it before saving.");

    /// <summary>An indicator is placed twice.</summary>
    /// <param name="field">The field of the request.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException WidgetDuplicated(string field) =>
        new("kpi_widget_duplicated", field, "The KPI is placed twice.");

    /// <summary>A widget leaves the grid.</summary>
    /// <param name="field">The field of the request.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException WidgetGridBounds(string field) =>
        new("kpi_widget_grid_bounds", field, "The widget does not fit the 12-column grid.");

    /// <summary>The critical boundary is looser than the warning boundary.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ThresholdOrder() =>
        new("kpi_threshold_order", "critical_value", "The critical value must be stricter than the warning value.");
}
