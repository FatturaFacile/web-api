<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Notary offices vertical (Mod 361 / Issue #607)
|--------------------------------------------------------------------------
| Rules and reference parameters of the vertical. Texts are never kept here: labels live in the translation seeders (NotaryCatalogTranslations,
| NotaryUiFrontendTranslations) and are served by GET /api/v1/verticals/notary/dictionary.
|
| The tax rates, the cadastral multipliers and the fixed amounts are REFERENCE values taken as a starting point of the practice: the notary must
| check them against the current Testo Unico dell'Imposta di Registro (D.P.R. 131/1986), D.Lgs. 347/1990, the Nota Integrata MUI instructions and
| the cantonal tariffs before relying on a liquidation. Percentages are written as percent (2.0 = 2 %), amounts in the currency of the jurisdiction.
| The Swiss cantonal values are estimates: the cantonal land registry and tax authority decide the amounts due.
*/
return [
    'jurisdictions' => ['IT', 'CH'],

    'cantons' => ['TI', 'GE', 'VD', 'VS', 'NE', 'BE', 'BS', 'FR'],

    'series' => ['atti_tra_vivi', 'ultima_volonta', 'protesti'],

    // Deed category -> repertory series.
    'category_series' => [
        'real_estate_conveyance' => 'atti_tra_vivi',
        'mortgage_deed' => 'atti_tra_vivi',
        'corporate_incorporation' => 'atti_tra_vivi',
        'corporate_minutes' => 'atti_tra_vivi',
        'share_transfer' => 'atti_tra_vivi',
        'donation' => 'atti_tra_vivi',
        'division' => 'atti_tra_vivi',
        'succession_will' => 'ultima_volonta',
        'protest' => 'protesti',
    ],

    'italy' => [
        // Cadastral value = cadastral income x 1.05 (revaluation) x multiplier; the multiplier is the legal one (110 / 120 / 80 / 60 / 40.8).
        'revaluation_factor' => 1.05,
        'multipliers' => [
            'prima_casa' => 110.0,
            'residential' => 120.0,
            'a10_d5' => 80.0,
            'd' => 60.0,
            'c1' => 40.8,
        ],
        // Cadastral categories of the appurtenances (pertinenze) that take the benefits of the main property.
        'appurtenance_categories' => ['C/2', 'C/6', 'C/7'],
        'scenarios' => [
            // registration_rate in percent; fixed amounts apply instead of the rate when the registration is not proportional.
            'prima_casa' => ['registration_rate' => 2.0, 'registration_fixed' => null, 'mortgage_tax' => 50.0, 'cadastral_tax' => 50.0, 'substitute_tax_rate' => 0.25, 'cadastral_group' => 'prima_casa'],
            'seconda_casa' => ['registration_rate' => 9.0, 'registration_fixed' => null, 'mortgage_tax' => 50.0, 'cadastral_tax' => 50.0, 'substitute_tax_rate' => 2.0, 'cadastral_group' => 'residential'],
            'agricultural_land' => ['registration_rate' => 12.0, 'registration_fixed' => null, 'mortgage_tax' => 50.0, 'cadastral_tax' => 50.0, 'substitute_tax_rate' => 2.0, 'cadastral_group' => 'residential'],
            'agricultural_land_other' => ['registration_rate' => 15.0, 'registration_fixed' => null, 'mortgage_tax' => 50.0, 'cadastral_tax' => 50.0, 'substitute_tax_rate' => 2.0, 'cadastral_group' => 'residential'],
            'vat_sale' => ['registration_rate' => null, 'registration_fixed' => 200.0, 'mortgage_tax' => 200.0, 'cadastral_tax' => 200.0, 'substitute_tax_rate' => 2.0, 'cadastral_group' => 'residential'],
            'fixed_deed' => ['registration_rate' => null, 'registration_fixed' => 200.0, 'mortgage_tax' => 0.0, 'cadastral_tax' => 0.0, 'substitute_tax_rate' => 2.0, 'cadastral_group' => 'residential'],
            'fixed_deed_low' => ['registration_rate' => null, 'registration_fixed' => 50.0, 'mortgage_tax' => 0.0, 'cadastral_tax' => 0.0, 'substitute_tax_rate' => 0.0, 'cadastral_group' => 'residential'],
        ],
        // Cadastral category -> multiplier group when the property is not residential (A/10 and D/5, D, C/1).
        'category_groups' => ['A/10' => 'a10_d5', 'D/5' => 'a10_d5', 'D' => 'd', 'C/1' => 'c1'],
        'registration_minimum' => 1000.0,
        'stamp_duty' => 230.0,
        'mortgage_fee' => 35.0,
        'vat_rate' => 22.0,
        'withholding_rate' => 20.0,
        'archive_tax_rate' => 10.0,
        // Contribution of the Cassa Nazionale del Notariato on the repertory fee (reference value, to be confirmed by the practice).
        'cassa_rate' => 4.0,
        // Cash payments above this amount are not allowed in a deed (art. 49 D.Lgs. 231/2007): the AML check flags them.
        'cash_limit' => 5000.0,
        // SOS (UIF) is reported by the AML officer; the score at which the check requires enhanced due diligence.
        'aml_enhanced_score' => 60,
    ],

    'switzerland' => [
        'vat_rate' => 8.1,
        // Per canton: land registry fee and transfer duty (per mille / percent of the price), cantonal stamp emolument of the deed, notary tariff
        // (percent of the price, minimum), top rate of the real estate capital gains tax (TUI / Grundstückgewinnsteuer) and the yearly relief.
        'cantons' => [
            'TI' => ['land_registry_permille' => 1.0, 'transfer_duty_percent' => 1.5, 'stamp_emolument' => 100.0, 'notary_percent' => 0.3, 'notary_minimum' => 600.0, 'gain_top_rate' => 30.0, 'gain_yearly_relief' => 1.5, 'gain_min_rate_share' => 0.3],
            'GE' => ['land_registry_permille' => 1.0, 'transfer_duty_percent' => 3.0, 'stamp_emolument' => 100.0, 'notary_percent' => 0.5, 'notary_minimum' => 800.0, 'gain_top_rate' => 50.0, 'gain_yearly_relief' => 2.0, 'gain_min_rate_share' => 0.2],
            'VD' => ['land_registry_permille' => 1.0, 'transfer_duty_percent' => 2.2, 'stamp_emolument' => 100.0, 'notary_percent' => 0.4, 'notary_minimum' => 700.0, 'gain_top_rate' => 30.0, 'gain_yearly_relief' => 1.0, 'gain_min_rate_share' => 0.3],
            'VS' => ['land_registry_permille' => 1.0, 'transfer_duty_percent' => 1.5, 'stamp_emolument' => 80.0, 'notary_percent' => 0.5, 'notary_minimum' => 600.0, 'gain_top_rate' => 35.0, 'gain_yearly_relief' => 1.5, 'gain_min_rate_share' => 0.3],
            'NE' => ['land_registry_permille' => 1.0, 'transfer_duty_percent' => 3.3, 'stamp_emolument' => 100.0, 'notary_percent' => 0.5, 'notary_minimum' => 700.0, 'gain_top_rate' => 30.0, 'gain_yearly_relief' => 1.5, 'gain_min_rate_share' => 0.3],
            'BE' => ['land_registry_permille' => 1.0, 'transfer_duty_percent' => 1.8, 'stamp_emolument' => 100.0, 'notary_percent' => 0.4, 'notary_minimum' => 700.0, 'gain_top_rate' => 40.0, 'gain_yearly_relief' => 1.0, 'gain_min_rate_share' => 0.3],
            'BS' => ['land_registry_permille' => 1.0, 'transfer_duty_percent' => 3.0, 'stamp_emolument' => 100.0, 'notary_percent' => 0.4, 'notary_minimum' => 700.0, 'gain_top_rate' => 60.0, 'gain_yearly_relief' => 3.0, 'gain_min_rate_share' => 0.1],
            'FR' => ['land_registry_permille' => 1.0, 'transfer_duty_percent' => 1.5, 'stamp_emolument' => 80.0, 'notary_percent' => 0.5, 'notary_minimum' => 600.0, 'gain_top_rate' => 30.0, 'gain_yearly_relief' => 1.5, 'gain_min_rate_share' => 0.3],
        ],
    ],

    // Repertory fee schedule (onorario repertoriale): fixed amount + percent of the value over `from`. Seeded into notary_fee_brackets; the rows of
    // the practice (tenant_id set) win over these global reference rows.
    'fee_brackets' => [
        'IT' => [
            ['from' => 0.0, 'to' => 25000.0, 'fixed' => 600.0, 'percent' => 0.0],
            ['from' => 25000.0, 'to' => 100000.0, 'fixed' => 600.0, 'percent' => 0.6],
            ['from' => 100000.0, 'to' => 500000.0, 'fixed' => 1050.0, 'percent' => 0.35],
            ['from' => 500000.0, 'to' => 2000000.0, 'fixed' => 2450.0, 'percent' => 0.15],
            ['from' => 2000000.0, 'to' => null, 'fixed' => 4700.0, 'percent' => 0.05],
        ],
        'CH' => [
            ['from' => 0.0, 'to' => 100000.0, 'fixed' => 500.0, 'percent' => 0.0],
            ['from' => 100000.0, 'to' => 1000000.0, 'fixed' => 500.0, 'percent' => 0.1],
            ['from' => 1000000.0, 'to' => null, 'fixed' => 1400.0, 'percent' => 0.03],
        ],
    ],

    // Fixed fee for the deeds without a significant value (wills, protests, minutes).
    'fee_without_value' => ['IT' => 300.0, 'CH' => 250.0],

    'mui' => [
        'xml_namespace' => 'urn:fatturafacile:notary:mui:1.0',
        'transmission_channel' => 'telematic',
    ],

    'ledger' => [
        // Interest accrued on the dedicated account is remitted to the State (Fondo PMI, art. 1 c. 63-67 L. 147/2013).
        'interest_remittance_fund' => 'FONDO_PMI',
        'checklist_items_real_estate' => ['visura_storica', 'ispezione_ipotecaria_ventennale', 'ape', 'cdu'],
    ],
];
