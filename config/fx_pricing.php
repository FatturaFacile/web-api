<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Dynamic multi-currency price lists (Issue #455)
|--------------------------------------------------------------------------
*/

return [
    // A spot rate older than this many days does not price anything (the guard reports the margin as unavailable, the corridor skips the day).
    'max_rate_age_days' => (int) env('FX_PRICING_MAX_RATE_AGE_DAYS', 5),

    // Last level of the minimum margin hierarchy (line or product override, product category, price list, company default): the minimum margin
    // in percent when neither the company nor the price list defines one.
    'default_min_margin_percentage' => env('FX_PRICING_DEFAULT_MIN_MARGIN', '10.0000'),

    // Tolerance of the FX corridor and clause threshold (percent) proposed when a price list does not define its own.
    'default_corridor_tolerance_pct' => env('FX_PRICING_DEFAULT_TOLERANCE', '2.5000'),

    // Consecutive days outside the corridor after which a repricing proposal is raised.
    'default_breach_days_threshold' => (int) env('FX_PRICING_DEFAULT_BREACH_DAYS', 3),

    // Roles that may unlock a blocked margin alert, besides the members granted the `approve-margin-override` permission.
    'approver_roles' => ['owner', 'admin', 'sales_manager'],

    // Roles notified when a price list leaves its FX corridor for the threshold of consecutive days (commercial managers and directors).
    'notify_roles' => ['owner', 'admin', 'sales_manager'],

    // Local time the corridors are evaluated each day, after the daily ECB / SNB rate ingestion (see config/currency_fx.php).
    'evaluate_at' => env('FX_PRICING_EVALUATE_AT', '17:00'),

    // Shortest reason a manager must give to unlock a margin alert.
    'override_reason_min_length' => 10,
];
