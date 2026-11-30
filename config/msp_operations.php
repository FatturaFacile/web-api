<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Software house, system integrator and MSP operations (Mod 281 / Issue #527)
|--------------------------------------------------------------------------
| Rules and reference values of the vertical. Texts are never kept here: labels live in the translation seeders (MspUiFrontendTranslations) and the
| API messages in lang/{it,en,de,fr}/msp_operations.php.
*/
return [
    // Defaults a new prepaid-hours contract starts from (every value can be overridden on the contract).
    'contract_defaults' => [
        'increment_minutes' => 15,
        'grace_minutes' => 0,
        'multiplier_mode' => 'highest',
        'timezone' => 'Europe/Rome',
        'holiday_country' => 'IT',
        'business_hours' => ['days' => [1, 2, 3, 4, 5], 'start' => '09:00', 'end' => '18:00'],
        // Holiday on-call counts double, after hours and weekends one and a half; an urgent (P1) ticket never costs less than one and a half.
        'band_multipliers' => ['business' => '1', 'after_hours' => '1.5', 'weekend' => '1.5', 'holiday' => '2'],
        'priority_multipliers' => ['P1' => '1.5', 'P2' => '1', 'P3' => '1', 'P4' => '1'],
        'renewal_tax_rate' => '22',
    ],

    // Targets of the default SLA matrix seeded for a company that has none: minutes of first response (FRT) and of resolution per priority.
    'default_sla_tiers' => [
        'P1' => ['frt_minutes' => 30, 'resolution_minutes' => 240, 'penalty_type' => 'percent_of_fee', 'penalty_value' => '5'],
        'P2' => ['frt_minutes' => 60, 'resolution_minutes' => 480, 'penalty_type' => 'percent_of_fee', 'penalty_value' => '2'],
        'P3' => ['frt_minutes' => 240, 'resolution_minutes' => 1440, 'penalty_type' => 'none', 'penalty_value' => '0'],
        'P4' => ['frt_minutes' => 480, 'resolution_minutes' => 4320, 'penalty_type' => 'none', 'penalty_value' => '0'],
    ],

    'sla' => [
        'warning_percent' => 80,
        'pause_statuses' => ['pending_customer'],
        'penalty_cap_percent' => '20',
    ],

    'cmdb' => [
        // A warranty or maintenance date this close counts as "expiring" and raises the alert.
        'expiring_window_days' => 60,
    ],

    'billing' => [
        'default_tax_rate' => '22',
        'swiss_tax_rate' => '8.10',
        'payment_terms_days' => 30,
        // At most this many missed billing periods are staged in one run.
        'max_catch_up_periods' => 12,
    ],

    'reconciliation' => [
        // Margin (percentage of the selling price) under which a matched line is flagged as a margin leak.
        'min_margin_percent' => 10,
    ],

    'kpi' => [
        'window_days' => 30,
        'trend_points' => 12,
    ],

    // Roles of the company that receive the alerts (low balance, expiring warranties, seat requests).
    'alert_roles' => ['owner', 'admin', 'accountant', 'service_manager', 'operations_manager'],
];
