<?php

declare(strict_types=1);

return [
    // Cost of one internal labor hour, used when a work order is completed without an explicit internal labor cost.
    'labor_rate_per_hour' => (float) env('EAM_LABOR_RATE_PER_HOUR', 45.0),

    // A preventive work order generated from a plan is scheduled this many hours ahead, and its capacity block starts then.
    'preventive_lead_hours' => (int) env('EAM_PREVENTIVE_LEAD_HOURS', 24),

    // A corrective work order raised at a breakdown needs the lockout / tagout permit before the repair starts.
    'loto_required_for_breakdown' => (bool) env('EAM_LOTO_REQUIRED_FOR_BREAKDOWN', true),

    // Statutory inspections due within this many days are "due soon".
    'due_soon_days' => (int) env('EAM_DUE_SOON_DAYS', 60),

    // Annual maintenance cost above this share of the replacement value raises a replacement alert on the dashboard.
    'cost_ratio_alert_percentage' => (float) env('EAM_COST_RATIO_ALERT_PERCENTAGE', 30.0),

    // A critical spare part raises one low stock notification per cooldown.
    'low_stock_alert_cooldown_hours' => (int) env('EAM_LOW_STOCK_COOLDOWN_HOURS', 12),

    // Roles of the company that receive the breakdown dispatch and the low stock notifications.
    'notified_roles' => ['owner', 'admin', 'operations_manager', 'service_manager', 'technician'],
];
