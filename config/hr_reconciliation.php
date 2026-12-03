<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Monthly payroll reconciliation (quadratura) of the working time records
|--------------------------------------------------------------------------
|
| Reference values of the rules checked before a payroll month is locked. None is a legal advice: collective agreements
| (CCL / CCNL) and the company policy may set other limits, which is why every value can be changed here.
|
*/
return [
    // Full-time weekly hours by jurisdiction: the FTE-based target of an employee is the full-time target times fte_ratio.
    'full_time_weekly_hours' => [
        'CH' => 42,
        'IT' => 40,
    ],

    // Daily rest thresholds in minutes. CH: art. 15a ArG / OLL 1 (11 h, never below 8 h); IT: art. 7 D.Lgs. 66/2003 (11 h).
    'daily_rest_minutes' => [
        'CH' => ['violation' => 480, 'reduced' => 660],
        'IT' => ['violation' => 660, 'reduced' => 660],
    ],

    'overtime' => [
        // IT: 250 h/year of overtime unless a CCNL sets another limit (art. 5 D.Lgs. 66/2003).
        'it_annual_limit_minutes' => 15000,
        // Optional company limit of overtime per month and employee (minutes); null disables the check.
        'monthly_limit_minutes' => null,
        // Positive surplus (minutes) over the target that, without any overtime rule, is flagged.
        'without_rule_minimum_minutes' => 60,
    ],

    // Minimum length of the reason that overrides blocking anomalies when locking a month.
    'override_reason_min_length' => 10,
];
