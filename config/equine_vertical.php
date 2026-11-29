<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Equine veterinary clinics, riding schools and stables (Mod 377 / Issue #623)
|--------------------------------------------------------------------------
| Rules and reference codes of the vertical. Texts are never kept here: labels live in the translation seeders (EquineFrontendTranslations,
| EquineCatalogTranslations) and are served by GET /api/v1/verticals/equine/dictionary.
|
| The antidoping detection times and the DPA / essential substance flags are REFERENCE values taken as a starting point of the clinic
| catalogue (rows with tenant_id null in equine_substances): the responsible veterinarian must check them against the current FEI
| Equine Prohibited Substances List / Clean Sport database and Regulation (EU) 122/2013 before relying on them in competition.
*/
return [
    'jurisdictions' => ['IT', 'CH'],

    'identifiers' => [
        // UELN: 3 digit country code, 3 character database code, 9 character horse number (15 characters in total).
        'ueln_pattern' => '/^\d{3}[0-9A-Z]{12}$/',
        // ISO 11784 / 11785 transponder: 15 digits.
        'microchip_pattern' => '/^\d{15}$/',
    ],

    'compliance' => [
        'due_soon_days' => 30,
        // FEI influenza rule: booster every 6 months, plus the buffer days the stable plans on top of the competition window.
        'fei_flu_interval_months' => 6,
        'fei_flu_buffer_days' => 7,
        'ehv_interval_months' => 6,
        'coggins_interval_months' => 12,
        'deworming_interval_days' => 90,
        'dentistry_interval_months' => 12,
    ],

    'dpa' => [
        // Regulation (EU) 122/2013 / 1950/2006: an essential substance given to a DPA horse imposes a 6 month (180 day) withdrawal and a passport note.
        'essential_withdrawal_days' => 180,
    ],

    'farrier' => [
        'default_interval_weeks' => 5,
        'min_interval_weeks' => 3,
        'max_interval_weeks' => 12,
        // Default cycle by service (weeks).
        'intervals' => [
            'TRIMMING' => 6,
            'STANDARD_FRONT_SHOEING' => 6,
            'FULL_4_SHOEING' => 5,
            'ORTHOPEDIC_HEART_BAR' => 5,
            'ORTHOPEDIC_EGG_BAR' => 5,
            'SILICONE_PADS_THERAPEUTIC' => 5,
        ],
    ],

    'reproduction' => [
        // Pregnancy checks after insemination (days) and the live foal guarantee window after birth (hours).
        'pregnancy_check_days' => [14, 28, 45],
        'lfg_hours' => 48,
        // Gestation used to expect the foaling date (days).
        'gestation_days' => 340,
        'uterine_edema_max' => 5,
    ],

    'lameness' => ['min' => 0, 'max' => 5],

    'vat' => [
        // Default rates of the services when the line does not carry one.
        'IT' => 22.0,
        'CH' => 8.1,
    ],

    'billing' => [
        // Sistema TS: veterinary expenses of a private individual are reported with this expense type ("SV").
        'health_expense_type' => 'SV',
        'health_expense_document_kind' => 'F',
    ],

    // Standard pre-purchase examination (5 stage protocol), see PpeProtocol.
    'ppe' => [
        'flexion_tests' => [
            ['code' => 'DIGITAL', 'limbs' => ['LF', 'RF', 'LH', 'RH']],
            ['code' => 'FETLOCK', 'limbs' => ['LF', 'RF', 'LH', 'RH']],
            ['code' => 'CARPAL', 'limbs' => ['LF', 'RF']],
            ['code' => 'TARSAL', 'limbs' => ['LH', 'RH']],
            ['code' => 'SPAVIN', 'limbs' => ['LH', 'RH']],
        ],
        'laryngeal_grades' => ['I', 'II', 'III', 'IV'],
        'min_radiographic_projections' => 24,
        'max_radiographic_projections' => 42,
        // Region, views of the core protocol (24 projections) and the optional extra views (up to 42 in total).
        'projections' => [
            ['region' => 'FOOT', 'limbs' => ['LF', 'RF'], 'core' => ['DP', 'LM', 'DP_UPRIGHT', 'SKYLINE'], 'extra' => []],
            ['region' => 'FOOT', 'limbs' => ['LH', 'RH'], 'core' => ['LM'], 'extra' => ['DP']],
            ['region' => 'FETLOCK', 'limbs' => ['LF', 'RF', 'LH', 'RH'], 'core' => ['LM', 'DP'], 'extra' => ['DMPLO', 'DLPMO']],
            ['region' => 'HOCK', 'limbs' => ['LH', 'RH'], 'core' => ['DP', 'LM'], 'extra' => ['DLPMO', 'DMPLO']],
            ['region' => 'STIFLE', 'limbs' => ['LH', 'RH'], 'core' => ['LM'], 'extra' => ['CDCR']],
            ['region' => 'SPINE', 'limbs' => [], 'core' => [], 'extra' => ['KISSING_CRANIAL', 'KISSING_CAUDAL']],
        ],
    ],

    // Reference catalogue of the antidoping / withdrawal rules (global rows, tenant_id null). Times are hours.
    // detection = FEI detection time, ia = detection time of an intra-articular administration (null: same), withdrawal = clinical withdrawal,
    // meat_days = days of withdrawal for a DPA horse, dpa_banned = never allowed on a DPA horse, essential = essential substance (6 months + passport).
    'substances' => [
        ['code' => 'phenylbutazone', 'category' => 'NSAID', 'detection' => 96, 'ia' => null, 'withdrawal' => 96, 'meat_days' => 0, 'dpa_banned' => true, 'essential' => false],
        ['code' => 'flunixin_meglumine', 'category' => 'NSAID', 'detection' => 48, 'ia' => null, 'withdrawal' => 48, 'meat_days' => 5, 'dpa_banned' => false, 'essential' => false],
        ['code' => 'meloxicam', 'category' => 'NSAID', 'detection' => 72, 'ia' => null, 'withdrawal' => 72, 'meat_days' => 5, 'dpa_banned' => false, 'essential' => false],
        ['code' => 'dexamethasone', 'category' => 'CORTICOSTEROID', 'detection' => 72, 'ia' => 168, 'withdrawal' => 72, 'meat_days' => 8, 'dpa_banned' => false, 'essential' => false],
        ['code' => 'triamcinolone_acetonide', 'category' => 'CORTICOSTEROID', 'detection' => 168, 'ia' => 504, 'withdrawal' => 168, 'meat_days' => 0, 'dpa_banned' => false, 'essential' => true],
        ['code' => 'methylprednisolone_acetate', 'category' => 'CORTICOSTEROID', 'detection' => 336, 'ia' => 720, 'withdrawal' => 336, 'meat_days' => 0, 'dpa_banned' => false, 'essential' => true],
        ['code' => 'betamethasone', 'category' => 'CORTICOSTEROID', 'detection' => 168, 'ia' => 336, 'withdrawal' => 168, 'meat_days' => 0, 'dpa_banned' => false, 'essential' => true],
        ['code' => 'detomidine', 'category' => 'SEDATIVE', 'detection' => 48, 'ia' => null, 'withdrawal' => 48, 'meat_days' => 2, 'dpa_banned' => false, 'essential' => false],
        ['code' => 'xylazine', 'category' => 'SEDATIVE', 'detection' => 48, 'ia' => null, 'withdrawal' => 48, 'meat_days' => 1, 'dpa_banned' => false, 'essential' => false],
        ['code' => 'acepromazine', 'category' => 'SEDATIVE', 'detection' => 96, 'ia' => null, 'withdrawal' => 96, 'meat_days' => 2, 'dpa_banned' => false, 'essential' => false],
        ['code' => 'omeprazole', 'category' => 'GASTRO', 'detection' => 24, 'ia' => null, 'withdrawal' => 24, 'meat_days' => 0, 'dpa_banned' => false, 'essential' => false],
        ['code' => 'procaine_penicillin', 'category' => 'ANTIBIOTIC', 'detection' => 72, 'ia' => null, 'withdrawal' => 72, 'meat_days' => 30, 'dpa_banned' => false, 'essential' => false],
        ['code' => 'trimethoprim_sulfa', 'category' => 'ANTIBIOTIC', 'detection' => 48, 'ia' => null, 'withdrawal' => 48, 'meat_days' => 10, 'dpa_banned' => false, 'essential' => true],
        ['code' => 'gentamicin', 'category' => 'ANTIBIOTIC', 'detection' => 72, 'ia' => 168, 'withdrawal' => 72, 'meat_days' => 0, 'dpa_banned' => false, 'essential' => true],
        ['code' => 'chloramphenicol', 'category' => 'ANTIBIOTIC', 'detection' => 72, 'ia' => null, 'withdrawal' => 72, 'meat_days' => 0, 'dpa_banned' => true, 'essential' => false],
        ['code' => 'clenbuterol', 'category' => 'OTHER', 'detection' => 336, 'ia' => null, 'withdrawal' => 336, 'meat_days' => 0, 'dpa_banned' => true, 'essential' => false],
        ['code' => 'hyaluronic_acid', 'category' => 'OTHER', 'detection' => 0, 'ia' => null, 'withdrawal' => 0, 'meat_days' => 0, 'dpa_banned' => false, 'essential' => false],
    ],
];
