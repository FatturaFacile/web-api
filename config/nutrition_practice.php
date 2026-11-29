<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Nutrition practice vertical (Mod 270 / Issue #516)
|--------------------------------------------------------------------------
|
| Biologist nutritionists, dietitians and medical dietologists (Italy and Switzerland). Every label of the vertical lives in the translation store
| (seeders NutritionVerticalDictionarySeeder, group NUTRITION) and is served by GET /api/v1/verticals/nutrition/dictionary.
| The fiscal rates, the Tariff 590 codes and the reference ranges below are REFERENCE values taken as a starting point of the practice: the practitioner
| and the tax advisor must check them against the current law and the current tariff structure before relying on them.
*/

return [
    'italy' => [
        // Integrative social security contribution on the professional fees, by professional category (percent of the taxable fee).
        'social_security' => [
            'biologist_nutritionist' => ['fund' => 'ENPAB', 'rate' => 4.0],
            'medical_dietologist' => ['fund' => 'ENPAM', 'rate' => 2.0],
            'dietitian' => ['fund' => null, 'rate' => 0.0],
        ],
        'vat_rate' => 22.0,
        // Art. 10 n. 18 D.P.R. 633/72 (diagnosis, treatment and rehabilitation services of the health professions): exempt, natura N4.
        'healthcare_vat_nature' => 'N4',
        'healthcare_legal_reference' => 'Art. 10, comma 1, n. 18, D.P.R. 633/72',
        'stamp_duty' => ['threshold' => 77.47, 'amount' => 2.00],
        // Sistema Tessera Sanitaria: SR = health services, AA = other expenses (non-healthcare).
        'sistema_ts' => ['healthcare_expense_type' => 'SR', 'other_expense_type' => 'AA', 'document_kind' => 'F'],
    ],

    'switzerland' => [
        // Medical services are exempt from VAT (art. 21 para. 2 no. 3 VAT Act): the tariff amount is the invoice amount.
        'vat_rate' => 0.0,
        'default_tax_point_value' => 1.00,
        'currency' => 'CHF',
        'tariff_590' => [
            // code => [units of 5 minutes, translation key of the description]
            '590.10' => ['units' => 12, 'label' => 'initial_consultation'],
            '590.20' => ['units' => 6, 'label' => 'follow_up_consultation'],
            '590.30' => ['units' => 4, 'label' => 'bia_measurement'],
            '590.40' => ['units' => 6, 'label' => 'diet_plan'],
        ],
        'cantons' => ['TI', 'GE', 'VD', 'VS', 'NE', 'BE', 'BS', 'FR', 'ZH', 'LU', 'GR', 'SG', 'AG', 'BL', 'SO', 'TG', 'JU', 'SZ', 'ZG', 'SH', 'AR', 'AI', 'GL', 'NW', 'OW', 'UR'],
        'xml_namespace' => 'http://www.forum-datenaustausch.ch/invoice',
    ],

    'clinical' => [
        // Physical activity levels offered by the form (value is the PAL multiplier of the TDEE).
        'pal_levels' => ['sedentary' => 1.20, 'light' => 1.375, 'moderate' => 1.55, 'active' => 1.725, 'very_active' => 1.90],
        // ECW/TBW thresholds: below `balanced_from` low; up to `borderline_from` balanced; up to `excess_from` borderline; above excess.
        'ecw_tbw' => ['balanced_from' => 0.360, 'borderline_from' => 0.390, 'excess_from' => 0.400],
    ],

    'diary' => [
        'photo_disk' => 'local',
        'photo_directory' => 'nutrition/diary',
        'max_photos' => 4,
        'max_photo_kb' => 8192,
    ],

    'reminders' => [
        'default_days_before' => 2,
        'follow_up_interval_days' => 30,
    ],
];
