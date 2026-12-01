<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| University and higher education student information system (Mod 400, issue #646)
|--------------------------------------------------------------------------
|
| Reference values of the Italian (CFU, 30/110, ISEE-U, PagoPA, ANS-MUR, Agenzia delle Entrate 730) and Swiss (ECTS, 1.0-6.0, CIU/FHV, QR-bill, SIUS/SHIS)
| regimes. The amounts are institution policy and change every academic year: they are reference defaults to be confirmed by the registrar office, and a
| degree program can override the tuition block through its own `tuition_config`.
|
*/

return [
    'grading' => [
        'it' => ['min_pass' => 18, 'max' => 30, 'laude_value' => 30, 'degree_scale' => 110],
        'ch' => ['min' => 1.0, 'max' => 6.0, 'pass' => 4.0, 'step' => 0.25],
    ],

    // Code of the institution in the ANS-MUR and SIUS / SHIS exports (can also be given with the export request).
    'institution_code' => env('UNIVERSITY_SIS_INSTITUTION_CODE'),

    // Days a student has to accept or reject a published grade before the silent consent accepts it.
    'decision_window_days' => 7,

    // Default graduation formula of a degree program (overridden by uni_degree_programs.graduation_formula).
    'graduation' => [
        'worst_cfu_drop' => 0,
        'in_course_bonus' => 2.0,
        'honors_bonus_per_laude' => 0.2,
        'honors_bonus_cap' => 2.0,
        'thesis_weight_ch' => 0.0,
        'ch_rounding_step' => 0.25,
        'max_commission_bonus' => 8.0,
        'laude_threshold' => 110,
        'final_exam_credits' => 0,
    ],

    // A study plan may not exceed the required credits by more than this fraction.
    'plan_max_over_required' => 0.15,

    'tuition' => [
        'it' => [
            // Student No-Tax Area (L. 232/2016, L. 160/2019): full exemption of the contribution up to the ISEE-U threshold.
            'no_tax_threshold' => 22000,
            'progressive_ceiling' => 90000,
            'min_tuition' => 200,
            'max_tuition' => 2400,
            'regional_tax' => 140,
            'stamp_duty' => 16,
            // CFU earned by 10 August needed to keep the exemption: second year / third year and later.
            'merit_cfu_year_2' => 10,
            'merit_cfu_year_3_plus' => 25,
            // CFU earned by 10 August that earn the merit reduction and its percentage.
            'merit_reduction_cfu' => 40,
            'merit_reduction_rate' => 0.10,
            'installments' => 3,
            'first_due' => '09-30',
            'interval_months' => 3,
            'rounding' => 5,
        ],
        'ch' => [
            // Semester fee by fiscal domicile of the student.
            'semester_fee' => ['cantonal' => 800.0, 'swiss' => 800.0, 'foreign' => 1600.0],
            'admin_fee' => 100.0,
            'installments' => 2,
            'first_due_autumn' => '09-15',
            'first_due_spring' => '02-15',
            'interval_months' => 6,
            // CIU / FHV annual contribution billed to the canton of origin by field group (reference defaults, to be confirmed against the agreement tariff).
            'ciu_rate_by_field_group' => ['humanities' => 9000.0, 'sciences' => 16000.0, 'engineering' => 18000.0, 'medicine' => 52000.0],
            'default_field_group' => 'engineering',
        ],
    ],

    // Default ECTS grade conversion: Italian 18-30 (30 with laude for A) and Swiss 1-6.
    'ects_conversion' => [
        'it' => ['A' => 30, 'B' => 28, 'C' => 25, 'D' => 22, 'E' => 18, 'F' => 0],
        'ch' => ['A' => 6.0, 'B' => 5.5, 'C' => 5.0, 'D' => 4.5, 'E' => 4.0, 'F' => 3.0],
        'it_laude_for_a' => false,
    ],

    // Percent of similarity above which the thesis is flagged for the supervisor.
    'plagiarism_max_similarity' => 25.0,

    // Open Badge 3.0 / Verifiable Credential context URLs.
    'badge' => [
        'contexts' => ['https://www.w3.org/ns/credentials/v2', 'https://purl.imsglobal.org/spec/ob/v3p0/context-3.0.3.json'],
        'issuer_url_key' => 'app.url',
    ],

    'virtual_stamp_duty' => ['amount' => 16.0, 'currency' => 'EUR'],
];
