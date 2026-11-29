<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Official statistical surveys UST/BFS and ISTAT (Mod 360 / Issue #606)
|--------------------------------------------------------------------------
| Reference values of the extraction and of the plausibility checks. They are configuration, not law: verify them against the current
| questionnaires of the offices before the first official delivery.
*/
return [
    // Disk that stores the generated official files and the protocol receipts.
    'disk' => env('STATISTICAL_SURVEYS_DISK', 'local'),

    // Payroll runs whose payslips feed the surveys (PayrollRun status values).
    'payroll_run_statuses' => ['Approved', 'Final'],

    // Plausibility bounds: weekly hours per FTE, and the average gross wage per head (CHF per month for LSE, EUR per year for SCI/PMI, EUR per quarter
    // for VELA).
    'bounds' => [
        'hours_per_fte_week_min' => 35.0,
        'hours_per_fte_week_max' => 48.0,
        'lse_monthly_wage_min' => 1500.0,
        'lse_monthly_wage_max' => 60000.0,
        'sci_annual_wage_min' => 8000.0,
        'sci_annual_wage_max' => 400000.0,
        'vela_quarter_wage_min' => 2400.0,
        'vela_quarter_wage_max' => 90000.0,
    ],

    // Activity rate bands of BESTA: full time from 90 %, part time I from 50 % to 89 %, part time II below 50 % (fraction of a full time position).
    'bands' => [
        'FULL_TIME' => [0.9, null],
        'PART_TIME_I' => [0.5, 0.9],
        'PART_TIME_II' => [null, 0.5],
    ],

    // Qualification of the ISTAT staff tables: job grade code prefixes and employment types of the HR master data.
    'qualifications' => [
        'EXECUTIVE' => ['grades' => ['DIR', 'EXEC'], 'employment_types' => []],
        'MIDDLE_MANAGER' => ['grades' => ['QUA', 'MGR', 'MID'], 'employment_types' => []],
        'WHITE_COLLAR' => ['grades' => ['IMP', 'WHITE', 'OFF', 'CLERK'], 'employment_types' => []],
        'BLUE_COLLAR' => ['grades' => ['OPE', 'BLUE', 'WORK'], 'employment_types' => []],
        'APPRENTICE' => ['grades' => ['APP'], 'employment_types' => ['apprentice', 'apprenticeship', 'trainee']],
    ],

    // Gender spellings of the HR and payroll master data.
    'genders' => [
        'M' => ['m', 'male', 'man', 'uomo', 'maschio', 'maennlich', 'mannlich', 'homme'],
        'F' => ['f', 'female', 'woman', 'donna', 'femmina', 'weiblich', 'femme'],
    ],

    // Countries of the euro area (ISO 3166-1 alpha-2); a customer country that is neither the home country nor listed here is extra-euro area.
    'euro_area' => ['AT', 'BE', 'HR', 'CY', 'EE', 'FI', 'FR', 'DE', 'GR', 'IE', 'IT', 'LV', 'LT', 'LU', 'MT', 'NL', 'PT', 'SK', 'SI', 'ES'],

    // Product category names (lower case fragments) that count as food in the DETT retail survey.
    'food_category_keywords' => ['food', 'aliment', 'grocery', 'bever', 'bevand', 'drink', 'lebensmittel', 'getr', 'epicer', 'boisson'],

    // Sales order types that count as e-commerce sales in DETT.
    'ecommerce_order_types' => ['ecommerce', 'e-commerce', 'web', 'webshop', 'online'],

    // Invoice types that reduce the turnover (credit notes).
    'credit_invoice_types' => ['credit_note', 'credit-note', 'credit', 'nota_credito', 'td04'],

    // Sales order statuses that do not count as received orders.
    'excluded_order_statuses' => ['draft', 'cancelled', 'canceled', 'rejected'],

    // Job opening statuses that are open vacancies.
    'open_vacancy_statuses' => ['published', 'internal_only'],

    // Stay statuses that count as guest presence in HESTA.
    'stay_statuses' => ['checked_in', 'checked_out'],

    // Rows per page of the drill-down.
    'drilldown_max_per_page' => 100,
];
