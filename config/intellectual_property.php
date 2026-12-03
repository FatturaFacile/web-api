<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Intellectual property, royalties and Patent Box (Mod 384 / Issue #630)
|--------------------------------------------------------------------------
|
| Every label of the module lives in the translation store (IntellectualPropertyFrontendTranslations and lang/{it,en,de,fr}/intellectual_property.php).
| The legal periods, official fees, tax rates and award parameters below are REFERENCE values taken as a starting point: the IP attorney and the tax
| advisor must check them against the current IPI / UIBM / EPO / EUIPO fee schedules, the CH-IT double taxation convention, Art. 24a-25a LAID,
| D.L. 146/2021 and Art. 64 CPI / Art. 332 CO before relying on them.
*/

return [
    // Paris Convention priority window (months from the earliest priority date).
    'priority_months' => [
        'PATENT' => 12,
        'UTILITY_MODEL' => 12,
        'INDUSTRIAL_DESIGN' => 6,
        'TRADEMARK' => 6,
    ],

    // PCT national phase entry (months from the earliest priority date).
    'pct' => [
        'default_months' => 30,
        'extended_months' => 31,
        'extended_offices' => ['EPO'],
        'extended_countries' => ['EP', 'HK', 'LU', 'TZ', 'UG'],
    ],

    // Statutory alerts (days before the due date) and grace period (months after the due date, with surcharge).
    'alert_days' => [90, 60, 30],
    'grace_period_months' => 6,
    'max_patent_annuity_year' => 20,

    // First annuity year of a patent by office (the IPI and the UIBM start later than the EPO).
    'first_annuity_year' => [
        'default' => 3,
        'EPO' => 3,
        'IPI_CH' => 4,
        'UIBM_IT' => 4,
    ],

    // Renewal cycles: trademarks every 10 years (up to 30), designs every 5 years (up to 25).
    'renewal' => [
        'trademark' => ['cycle_years' => 10, 'cycles' => 3],
        'design' => ['cycle_years' => 5, 'cycles' => 5],
    ],

    // Official fee of an annuity or renewal (reference amounts per office and band, in the currency of the office) and the late surcharge.
    'fees' => [
        'currency' => ['IPI_CH' => 'CHF', 'UIBM_IT' => 'EUR', 'EPO' => 'EUR', 'EUIPO' => 'EUR', 'WIPO_PCT' => 'CHF', 'WIPO_MADRID' => 'CHF', 'USPTO' => 'USD', 'CNIPA' => 'USD', 'OTHER' => 'EUR'],
        // [from year, official fee]; the last band whose "from year" is not above the year applies.
        'annuity' => [
            'IPI_CH' => [[4, 100.0], [8, 200.0], [12, 300.0], [16, 400.0]],
            'UIBM_IT' => [[4, 60.0], [8, 120.0], [12, 200.0], [16, 280.0]],
            'EPO' => [[3, 505.0], [4, 630.0], [5, 880.0], [6, 1135.0], [7, 1260.0], [8, 1385.0], [9, 1560.0], [10, 1775.0], [11, 1775.0], [12, 1775.0], [13, 1775.0], [14, 1775.0], [15, 1775.0], [16, 1775.0], [17, 1775.0], [18, 1775.0], [19, 1775.0], [20, 1775.0]],
            'default' => [[3, 150.0], [8, 400.0], [12, 800.0]],
        ],
        'trademark_renewal' => ['IPI_CH' => 400.0, 'UIBM_IT' => 290.0, 'EUIPO' => 850.0, 'WIPO_MADRID' => 653.0, 'default' => 450.0],
        'design_renewal' => ['IPI_CH' => 200.0, 'UIBM_IT' => 100.0, 'EUIPO' => 90.0, 'default' => 150.0],
        'attorney_fee' => 150.0,
        'late_surcharge_pct' => ['EPO' => 50.0, 'default' => 25.0],
    ],

    // Employee inventors (Art. 64 CPI, Art. 332 CO): the award is the share of the patent value that belongs to the inventor after the company contribution.
    'inventor_award' => [
        // Factor applied to the fair value by invention category (a service invention is presumed paid by the salary).
        'category_factor' => [
            'IT_ART_64_CPI' => ['SERVICE_INVENTION' => 1.0, 'COMPANY_INVENTION' => 1.0, 'OCCASIONAL_INVENTION' => 1.0],
            'CH_ART_332_CO' => ['SERVICE_INVENTION' => 1.0, 'COMPANY_INVENTION' => 1.0, 'OCCASIONAL_INVENTION' => 1.0],
            'CONTRACTUAL' => ['SERVICE_INVENTION' => 1.0, 'COMPANY_INVENTION' => 1.0, 'OCCASIONAL_INVENTION' => 1.0],
        ],
        // Share of the fair value of a SERVICE invention that the salary already remunerates (the inventive activity is the object of the contract).
        'service_salary_inclusion_pct' => ['IT_ART_64_CPI' => 100.0, 'CH_ART_332_CO' => 100.0, 'CONTRACTUAL' => 0.0],
        // Cap of the award as a multiple of the annual salary (Swiss practice weighs the position and the salary of the employee); null = no cap.
        'salary_cap_multiple' => ['IT_ART_64_CPI' => null, 'CH_ART_332_CO' => 2.0, 'CONTRACTUAL' => null],
    ],

    // Withholding on royalties between CH and IT (CDI Art. 12) and under the EU Interest and Royalties Directive.
    'withholding' => [
        'CDI_CH_IT_5_PERCENT' => 5.0,
        'EU_INTEREST_ROYALTIES_DIRECTIVE' => 0.0,
        'NONE' => 0.0,
    ],

    'patent_box' => [
        // OECD BEPS Action 5 nexus: min(1, (a + b) x uplift / (a + b + c + d)); the uplift is capped at 30%.
        'nexus_uplift' => 1.30,
        'ch' => [
            // Art. 24b LAID: the cantons may relieve up to 90% of the net IP profit.
            'max_relief_pct' => 90.0,
            'default_relief_pct' => 90.0,
            // Art. 25a LAID: additional R&D deduction up to 50% (total 150%) of the personnel expense, plus 35% of the third party mandates.
            'rd_super_deduction_rate' => 1.50,
        ],
        'it' => [
            // D.L. 146/2021: deduction increased by 110% of the eligible costs (the bonus is unlocked when the right is granted, recapture of 8 years).
            'super_deduction_rate' => 1.10,
            'recapture_years' => 8,
            // IRES + IRAP, used to translate the deduction into a tax saving.
            'ires_rate_pct' => 24.0,
            'irap_rate_pct' => 3.9,
        ],
        'ch_tax_rate_pct' => 14.0,
    ],

    // Royalty billing: the product of the royalty line of the generated invoice.
    'invoice' => [
        'line_description_key' => 'intellectual_property.invoice.royalty_line',
        'tax_rate_out' => 0.0,
    ],
];
