<?php

declare(strict_types=1);

/*
 * Project timesheets and expense reports (Mod 080). Every figure below is a default the company can change; none is
 * a statement of what the law requires for its own contracts.
 */
return [
    /*
     * Activity types of the grid and the timer. The label is the translation key served by the API.
     */
    'activity_types' => [
        'DEVELOPMENT', 'DESIGN', 'ANALYSIS', 'TESTING', 'MEETING', 'SUPPORT', 'MANAGEMENT', 'TRAVEL', 'TRAINING', 'ADMINISTRATION',
    ],

    /*
     * A stopped timer is rounded up to a multiple of this many minutes (1 = no rounding). It never rounds to zero:
     * a timer that ran for at least one second logs at least one block.
     */
    'timer_rounding_minutes' => 1,

    /*
     * Attendance reconciliation (Mod 072). A day matches when the difference between the clocked and the logged hours
     * does not exceed the tolerance. The weekly ceilings only raise a flag: the first is the weekly maximum of the
     * Swiss Labour Act for the personnel of the company (45 h office and technical staff, 50 h others), the second the
     * average weekly maximum of Legislative Decree 66/2003 (48 h with overtime).
     */
    'reconciliation' => [
        'tolerance_hours' => '0.25',
        'CH' => ['weekly_max_hours' => '50', 'daily_max_hours' => '14'],
        'IT' => ['weekly_max_hours' => '48', 'daily_max_hours' => '13'],
    ],

    /*
     * Expense reports. The mileage rate is per kilometre in the currency of the report; companies override it with the
     * rate of their travel policy (the Swiss and Italian reimbursement tables differ and change yearly).
     */
    'expenses' => [
        'currencies' => ['CHF', 'EUR'],
        'default_mileage_rate' => ['CHF' => '0.70', 'EUR' => '0.45'],
        'receipt_disk' => env('PROJECT_EXPENSE_RECEIPT_DISK', 'local'),
        'receipt_directory' => 'project-expense-receipts',
        'receipt_max_kb' => 10240,
    ],

    /*
     * Workflow definitions (Mod 006) the company may configure. Without a definition the managers decide through the
     * approval endpoints.
     */
    'workflows' => [
        'timesheet_period' => 'PROJECT_TIMESHEET_APPROVAL',
        'expense_report' => 'PROJECT_EXPENSE_REPORT_APPROVAL',
    ],
];
