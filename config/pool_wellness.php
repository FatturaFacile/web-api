<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Swimming pools, wellness centers and water treatment (Mod 362 / Issue #608)
|--------------------------------------------------------------------------
| Rules and reference values of the vertical. Texts are never kept here: labels live in the translation seeders (PoolWellnessCatalogTranslations,
| PoolWellnessUiFrontendTranslations) and are served by GET /api/v1/verticals/pool-wellness/dictionary.
|
| The normative limits of the standard profiles and the default dosing rates are REFERENCE VALUES taken from the public summaries of the Italian
| Accordo Stato-Regioni 16/01/2003, UNI 10637:2024 and Swiss SIA 385/9 (FOPH/BAG/UFAEG, cantonal chemist rules). The responsible technician must
| check them against the current texts and the ordinances of the local authority (ASL/ATS, cantonal chemist) before relying on them.
*/

return [
    'currency' => ['IT' => 'EUR', 'CH' => 'CHF'],

    'vat' => ['IT' => 22.0, 'CH' => 8.1],

    /*
     * Langelier Saturation Index: pHs = (9.3 + A + B) - (C + D), A = (log10(TDS) - 1) / 10, B = -13.12 * log10(T + 273) + 34.55,
     * C = log10(calcium hardness as CaCO3) - 0.4, D = log10(alkalinity as CaCO3). LSI = pH - pHs.
     */
    'lsi' => [
        'corrosive_below' => -0.3,
        'scale_forming_above' => 0.3,
        // The TDS of a reading that has none is estimated from the dissolved species that were measured.
        'tds_estimation' => ['base' => 250.0, 'hardness_factor' => 0.6, 'alkalinity_factor' => 0.8, 'cyanuric_factor' => 1.0, 'salinity_factor' => 1000.0],
        'default_temperature_celsius' => 28.0,
    ],

    // Breakpoint chlorination needs ten times the combined chlorine as free chlorine.
    'breakpoint_factor' => 10.0,

    // pH buffer correction of the pH rules: the reference alkalinity of the empirical doses and the clamp of the factor.
    'dosing' => ['reference_alkalinity' => 100.0, 'buffer_min_factor' => 0.5, 'buffer_max_factor' => 2.0],

    /*
     * Limits per profile and parameter: min / max are the normative limits (outside them the parameter is a WARNING), critical_min / critical_max
     * the limits beyond which the water is NON_COMPLIANT_CRITICAL and the pool should be closed to bathers, ideal_min / ideal_max the operating
     * window the dosing engine steers to (the target is its middle).
     */
    'standards' => [
        'NONE_PRIVATE' => [
            'region' => null,
            'ranges' => [
                'ph' => ['min' => 6.5, 'max' => 7.5, 'ideal_min' => 7.0, 'ideal_max' => 7.4, 'critical_min' => 6.0, 'critical_max' => 8.0],
                'free_chlorine_mg_l' => ['min' => 0.7, 'max' => 1.5, 'ideal_min' => 1.0, 'ideal_max' => 1.2, 'critical_min' => 0.2, 'critical_max' => 3.0],
                'combined_chlorine_mg_l' => ['min' => null, 'max' => 0.4, 'ideal_min' => null, 'ideal_max' => 0.2, 'critical_min' => null, 'critical_max' => 1.0],
                'cyanuric_acid_mg_l' => ['min' => null, 'max' => 75.0, 'ideal_min' => 20.0, 'ideal_max' => 50.0, 'critical_min' => null, 'critical_max' => 150.0],
                'total_alkalinity_tac_mg_l' => ['min' => 60.0, 'max' => 150.0, 'ideal_min' => 80.0, 'ideal_max' => 120.0, 'critical_min' => null, 'critical_max' => null],
                'calcium_hardness_th_mg_l' => ['min' => 100.0, 'max' => 400.0, 'ideal_min' => 150.0, 'ideal_max' => 300.0, 'critical_min' => null, 'critical_max' => null],
                'redox_potential_mv' => ['min' => 650.0, 'max' => null, 'ideal_min' => 700.0, 'ideal_max' => 750.0, 'critical_min' => 500.0, 'critical_max' => null],
                'salinity_g_l' => ['min' => 2.5, 'max' => 6.0, 'ideal_min' => 3.0, 'ideal_max' => 5.0, 'critical_min' => null, 'critical_max' => null],
                'water_temperature_celsius' => ['min' => null, 'max' => 32.0, 'ideal_min' => null, 'ideal_max' => 28.0, 'critical_min' => null, 'critical_max' => 40.0],
            ],
        ],
        'UNI_10637_CLASS_A' => [
            'region' => 'IT',
            'ranges' => [
                'ph' => ['min' => 6.5, 'max' => 7.5, 'ideal_min' => 7.0, 'ideal_max' => 7.4, 'critical_min' => 6.0, 'critical_max' => 8.0],
                'free_chlorine_mg_l' => ['min' => 0.7, 'max' => 1.5, 'ideal_min' => 1.0, 'ideal_max' => 1.2, 'critical_min' => 0.4, 'critical_max' => 3.0],
                'combined_chlorine_mg_l' => ['min' => null, 'max' => 0.4, 'ideal_min' => null, 'ideal_max' => 0.2, 'critical_min' => null, 'critical_max' => 0.8],
                'cyanuric_acid_mg_l' => ['min' => null, 'max' => 75.0, 'ideal_min' => 20.0, 'ideal_max' => 50.0, 'critical_min' => null, 'critical_max' => 150.0],
                'total_alkalinity_tac_mg_l' => ['min' => 60.0, 'max' => 150.0, 'ideal_min' => 80.0, 'ideal_max' => 120.0, 'critical_min' => null, 'critical_max' => null],
                'calcium_hardness_th_mg_l' => ['min' => 100.0, 'max' => 400.0, 'ideal_min' => 150.0, 'ideal_max' => 300.0, 'critical_min' => null, 'critical_max' => null],
                'redox_potential_mv' => ['min' => 750.0, 'max' => null, 'ideal_min' => 750.0, 'ideal_max' => 800.0, 'critical_min' => 650.0, 'critical_max' => null],
                'salinity_g_l' => ['min' => 2.5, 'max' => 6.0, 'ideal_min' => 3.0, 'ideal_max' => 5.0, 'critical_min' => null, 'critical_max' => null],
                'water_temperature_celsius' => ['min' => null, 'max' => 30.0, 'ideal_min' => null, 'ideal_max' => 28.0, 'critical_min' => null, 'critical_max' => 35.0],
            ],
        ],
        'UNI_10637_CLASS_B' => [
            'region' => 'IT',
            'ranges' => [
                'ph' => ['min' => 6.5, 'max' => 7.5, 'ideal_min' => 7.0, 'ideal_max' => 7.4, 'critical_min' => 6.0, 'critical_max' => 8.0],
                'free_chlorine_mg_l' => ['min' => 0.6, 'max' => 1.5, 'ideal_min' => 0.9, 'ideal_max' => 1.2, 'critical_min' => 0.3, 'critical_max' => 3.0],
                'combined_chlorine_mg_l' => ['min' => null, 'max' => 0.4, 'ideal_min' => null, 'ideal_max' => 0.2, 'critical_min' => null, 'critical_max' => 0.9],
                'cyanuric_acid_mg_l' => ['min' => null, 'max' => 75.0, 'ideal_min' => 20.0, 'ideal_max' => 50.0, 'critical_min' => null, 'critical_max' => 150.0],
                'total_alkalinity_tac_mg_l' => ['min' => 60.0, 'max' => 150.0, 'ideal_min' => 80.0, 'ideal_max' => 120.0, 'critical_min' => null, 'critical_max' => null],
                'calcium_hardness_th_mg_l' => ['min' => 100.0, 'max' => 400.0, 'ideal_min' => 150.0, 'ideal_max' => 300.0, 'critical_min' => null, 'critical_max' => null],
                'redox_potential_mv' => ['min' => 700.0, 'max' => null, 'ideal_min' => 720.0, 'ideal_max' => 780.0, 'critical_min' => 600.0, 'critical_max' => null],
                'salinity_g_l' => ['min' => 2.5, 'max' => 6.0, 'ideal_min' => 3.0, 'ideal_max' => 5.0, 'critical_min' => null, 'critical_max' => null],
                'water_temperature_celsius' => ['min' => null, 'max' => 32.0, 'ideal_min' => null, 'ideal_max' => 28.0, 'critical_min' => null, 'critical_max' => 38.0],
            ],
        ],
        'UNI_10637_CLASS_C' => [
            'region' => 'IT',
            'ranges' => [
                'ph' => ['min' => 6.5, 'max' => 7.5, 'ideal_min' => 7.0, 'ideal_max' => 7.4, 'critical_min' => 6.0, 'critical_max' => 8.0],
                'free_chlorine_mg_l' => ['min' => 0.5, 'max' => 1.5, 'ideal_min' => 0.8, 'ideal_max' => 1.2, 'critical_min' => 0.2, 'critical_max' => 3.0],
                'combined_chlorine_mg_l' => ['min' => null, 'max' => 0.4, 'ideal_min' => null, 'ideal_max' => 0.2, 'critical_min' => null, 'critical_max' => 1.0],
                'cyanuric_acid_mg_l' => ['min' => null, 'max' => 75.0, 'ideal_min' => 20.0, 'ideal_max' => 50.0, 'critical_min' => null, 'critical_max' => 150.0],
                'total_alkalinity_tac_mg_l' => ['min' => 60.0, 'max' => 150.0, 'ideal_min' => 80.0, 'ideal_max' => 120.0, 'critical_min' => null, 'critical_max' => null],
                'calcium_hardness_th_mg_l' => ['min' => 100.0, 'max' => 400.0, 'ideal_min' => 150.0, 'ideal_max' => 300.0, 'critical_min' => null, 'critical_max' => null],
                'redox_potential_mv' => ['min' => 650.0, 'max' => null, 'ideal_min' => 700.0, 'ideal_max' => 750.0, 'critical_min' => 550.0, 'critical_max' => null],
                'salinity_g_l' => ['min' => 2.5, 'max' => 6.0, 'ideal_min' => 3.0, 'ideal_max' => 5.0, 'critical_min' => null, 'critical_max' => null],
                'water_temperature_celsius' => ['min' => null, 'max' => 32.0, 'ideal_min' => null, 'ideal_max' => 28.0, 'critical_min' => null, 'critical_max' => 40.0],
            ],
        ],
        'SIA_385_9' => [
            'region' => 'CH',
            'ranges' => [
                'ph' => ['min' => 6.8, 'max' => 7.6, 'ideal_min' => 7.0, 'ideal_max' => 7.4, 'critical_min' => 6.4, 'critical_max' => 8.0],
                'free_chlorine_mg_l' => ['min' => 0.3, 'max' => 0.6, 'ideal_min' => 0.4, 'ideal_max' => 0.5, 'critical_min' => 0.1, 'critical_max' => 1.0],
                'combined_chlorine_mg_l' => ['min' => null, 'max' => 0.2, 'ideal_min' => null, 'ideal_max' => 0.1, 'critical_min' => null, 'critical_max' => 0.4],
                // Stabiliser is not admitted in public water: any trace is a warning, a real build-up is critical.
                'cyanuric_acid_mg_l' => ['min' => null, 'max' => 0.0, 'ideal_min' => null, 'ideal_max' => 0.0, 'critical_min' => null, 'critical_max' => 30.0],
                'total_alkalinity_tac_mg_l' => ['min' => 60.0, 'max' => 150.0, 'ideal_min' => 80.0, 'ideal_max' => 120.0, 'critical_min' => null, 'critical_max' => null],
                'calcium_hardness_th_mg_l' => ['min' => 100.0, 'max' => 400.0, 'ideal_min' => 150.0, 'ideal_max' => 300.0, 'critical_min' => null, 'critical_max' => null],
                'redox_potential_mv' => ['min' => 750.0, 'max' => null, 'ideal_min' => 750.0, 'ideal_max' => 800.0, 'critical_min' => 650.0, 'critical_max' => null],
                'salinity_g_l' => ['min' => 2.5, 'max' => 6.0, 'ideal_min' => 3.0, 'ideal_max' => 5.0, 'critical_min' => null, 'critical_max' => null],
                'water_temperature_celsius' => ['min' => null, 'max' => 34.0, 'ideal_min' => null, 'ideal_max' => 30.0, 'critical_min' => null, 'critical_max' => 40.0],
            ],
        ],
    ],

    /*
     * Default dosing rules (global rows, tenant_id null, seeded by PoolWellnessReferenceSeeder). A company can add its own rows for a target; the
     * lowest priority of the company rows wins over the global ones.
     *   PER_DELTA:       amount_per_m3 of product per m3 for every per_delta of change (pH rules per 0.1, mg/L rules per 1).
     *   ACTIVE_CONTENT:  dose = delta mg/L * volume / (concentration / 100), as grams (solids) or milliliters (liquids, % w/v).
     *   FIXED:           amount_per_m3 per m3 whenever the rule is triggered.
     */
    'dosing_rules' => [
        ['code' => 'PH_MINUS_GRANULES', 'chemical_code' => 'PH_MINUS_GRANULES', 'target' => 'PH_DOWN', 'mode' => 'PER_DELTA', 'amount_per_m3' => 7.0, 'per_delta' => 0.1, 'unit' => 'G', 'concentration' => 100.0, 'priority' => 10],
        ['code' => 'PH_MINUS_LIQUID_ACID', 'chemical_code' => 'PH_MINUS_LIQUID_ACID', 'target' => 'PH_DOWN', 'mode' => 'PER_DELTA', 'amount_per_m3' => 6.0, 'per_delta' => 0.1, 'unit' => 'ML', 'concentration' => 15.0, 'priority' => 20],
        ['code' => 'PH_PLUS', 'chemical_code' => 'PH_PLUS', 'target' => 'PH_UP', 'mode' => 'PER_DELTA', 'amount_per_m3' => 10.0, 'per_delta' => 0.1, 'unit' => 'G', 'concentration' => 100.0, 'priority' => 10],
        ['code' => 'SODIUM_HYPOCHLORITE_12', 'chemical_code' => 'SODIUM_HYPOCHLORITE_12', 'target' => 'FREE_CHLORINE_UP', 'mode' => 'ACTIVE_CONTENT', 'amount_per_m3' => 0.0, 'per_delta' => 1.0, 'unit' => 'ML', 'concentration' => 12.0, 'priority' => 10],
        ['code' => 'SODIUM_HYPOCHLORITE_14', 'chemical_code' => 'SODIUM_HYPOCHLORITE_14', 'target' => 'FREE_CHLORINE_UP', 'mode' => 'ACTIVE_CONTENT', 'amount_per_m3' => 0.0, 'per_delta' => 1.0, 'unit' => 'ML', 'concentration' => 14.0, 'priority' => 20],
        ['code' => 'CALCIUM_HYPOCHLORITE_70', 'chemical_code' => 'CALCIUM_HYPOCHLORITE_70', 'target' => 'FREE_CHLORINE_UP', 'mode' => 'ACTIVE_CONTENT', 'amount_per_m3' => 0.0, 'per_delta' => 1.0, 'unit' => 'G', 'concentration' => 70.0, 'priority' => 30],
        ['code' => 'DICHLOR', 'chemical_code' => 'DICHLOR', 'target' => 'FREE_CHLORINE_UP', 'mode' => 'ACTIVE_CONTENT', 'amount_per_m3' => 0.0, 'per_delta' => 1.0, 'unit' => 'G', 'concentration' => 56.0, 'priority' => 40],
        ['code' => 'TRICHLOR', 'chemical_code' => 'TRICHLOR', 'target' => 'FREE_CHLORINE_UP', 'mode' => 'ACTIVE_CONTENT', 'amount_per_m3' => 0.0, 'per_delta' => 1.0, 'unit' => 'G', 'concentration' => 90.0, 'priority' => 50],
        ['code' => 'SHOCK_CALCIUM_HYPOCHLORITE_70', 'chemical_code' => 'CALCIUM_HYPOCHLORITE_70', 'target' => 'SHOCK_CHLORINATION', 'mode' => 'ACTIVE_CONTENT', 'amount_per_m3' => 0.0, 'per_delta' => 1.0, 'unit' => 'G', 'concentration' => 70.0, 'priority' => 10],
        ['code' => 'SHOCK_SODIUM_HYPOCHLORITE_14', 'chemical_code' => 'SODIUM_HYPOCHLORITE_14', 'target' => 'SHOCK_CHLORINATION', 'mode' => 'ACTIVE_CONTENT', 'amount_per_m3' => 0.0, 'per_delta' => 1.0, 'unit' => 'ML', 'concentration' => 14.0, 'priority' => 20],
        ['code' => 'SODIUM_BICARBONATE', 'chemical_code' => 'SODIUM_BICARBONATE', 'target' => 'TAC_UP', 'mode' => 'PER_DELTA', 'amount_per_m3' => 1.7, 'per_delta' => 1.0, 'unit' => 'G', 'concentration' => 100.0, 'priority' => 10],
        ['code' => 'CALCIUM_CHLORIDE', 'chemical_code' => 'CALCIUM_CHLORIDE', 'target' => 'CALCIUM_UP', 'mode' => 'PER_DELTA', 'amount_per_m3' => 1.47, 'per_delta' => 1.0, 'unit' => 'G', 'concentration' => 77.0, 'priority' => 10],
        ['code' => 'FLOCCULANT', 'chemical_code' => 'FLOCCULANT', 'target' => 'FLOCCULANT', 'mode' => 'FIXED', 'amount_per_m3' => 5.0, 'per_delta' => 1.0, 'unit' => 'ML', 'concentration' => 100.0, 'priority' => 10],
        ['code' => 'ALGAECIDE', 'chemical_code' => 'ALGAECIDE', 'target' => 'ALGAECIDE', 'mode' => 'FIXED', 'amount_per_m3' => 3.0, 'per_delta' => 1.0, 'unit' => 'ML', 'concentration' => 100.0, 'priority' => 10],
    ],

    // Checklists of the visit types (codes only; the labels are POOL.STEP.<code>).
    'checklists' => [
        'OPENING' => ['COVER_REMOVAL', 'PUMP_CONTROLLER_REASSEMBLY', 'FILTER_MEDIA_CHECK', 'FILTER_BACKWASH', 'BALANCE_TANK_CLEANING', 'BOTTOM_VACUUMING', 'WATERLINE_BRUSHING', 'CHEMICAL_DOSING', 'WATER_TESTING'],
        'WEEKLY' => ['BOTTOM_VACUUMING', 'WATERLINE_BRUSHING', 'FILTER_BACKWASH', 'WATER_TESTING', 'CHEMICAL_DOSING'],
        'BIWEEKLY' => ['BOTTOM_VACUUMING', 'WATERLINE_BRUSHING', 'FILTER_BACKWASH', 'BALANCE_TANK_CLEANING', 'WATER_TESTING', 'CHEMICAL_DOSING'],
        'WINTERIZING' => ['BOTTOM_VACUUMING', 'WATERLINE_BRUSHING', 'FILTER_BACKWASH', 'BALANCE_TANK_CLEANING', 'CHEMICAL_DOSING', 'LINES_DRAINAGE', 'EQUIPMENT_CONSERVATION', 'COVER_INSTALLATION'],
        'SHOCK' => ['WATER_TESTING', 'CHEMICAL_DOSING', 'FILTER_BACKWASH'],
        'EXTRA' => ['WATER_TESTING', 'CHEMICAL_DOSING'],
    ],

    'campaign' => [
        // Installations a crew serves per working day, and the weekdays (ISO 1 = Monday) a campaign or a route uses.
        'visits_per_day' => 6,
        'working_days' => [1, 2, 3, 4, 5],
        'max_window_days' => 183,
        'opening_months' => [3, 4, 5],
        'winterizing_months' => [9, 10, 11],
    ],

    'visit' => [
        'photo_max_kilobytes' => 3072,
        'photo_mime_types' => ['image/jpeg', 'image/png', 'image/webp'],
        'photo_disk' => env('POOL_WELLNESS_PHOTO_DISK', 'local'),
    ],

    // Maintenance and warranty warning window of the technical room assets, in days.
    'asset' => ['expiring_days' => 60],

    // Vendor field names accepted by the photometer / controller ingestion (lower case, without spaces).
    'ingestion' => [
        'aliases' => [
            'ph' => ['ph'],
            'free_chlorine_mg_l' => ['freechlorine', 'freecl', 'fc', 'freechlor', 'chlorlibero', 'chlorefree', 'freies chlor', 'free_chlorine_mg_l', 'cl2free'],
            'total_chlorine_mg_l' => ['totalchlorine', 'totalcl', 'tc', 'gesamtchlor', 'chlortotale', 'total_chlorine_mg_l', 'cl2total'],
            'cyanuric_acid_mg_l' => ['cyanuricacid', 'cya', 'stabilizer', 'stabilizzante', 'cyanuric_acid_mg_l'],
            'total_alkalinity_tac_mg_l' => ['totalalkalinity', 'alkalinity', 'tac', 'alcalinity', 'alcalinita', 'total_alkalinity_tac_mg_l'],
            'calcium_hardness_th_mg_l' => ['calciumhardness', 'hardness', 'th', 'ch', 'durezzacalcica', 'calcium_hardness_th_mg_l'],
            'redox_potential_mv' => ['redox', 'orp', 'redoxmv', 'orpmv', 'redox_potential_mv'],
            'salinity_g_l' => ['salinity', 'salt', 'salinita', 'salinity_g_l'],
            'tds_mg_l' => ['tds', 'tds_mg_l'],
            'water_temperature_celsius' => ['temperature', 'temp', 'watertemperature', 'temperatureacqua', 'temperaturec', 'tempc', 'water_temperature_celsius'],
            'ambient_temperature_celsius' => ['ambienttemperature', 'airtemperature', 'ambient_temperature_celsius'],
        ],
        // Photometers in mmol/L or other units are not converted: only mg/L, mV, g/L and degrees Celsius payloads are accepted.
        'devices' => ['POOLLAB', 'LOVIBOND', 'CONTROLLER'],
    ],
];
