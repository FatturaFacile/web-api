<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Corporate insurance and claims (Mod 225 / Issue #471)
|--------------------------------------------------------------------------
|
| Every label of the module lives in the translation store (seeder CorporateInsuranceFrontendTranslations, served by GET /api/v1/corporate-insurance/dictionaries).
| The tax rates below are REFERENCE values used as a starting point: the insurance tax of Italy (imposta sulle assicurazioni, L. 1216/1961) and the
| Swiss federal stamp duty on insurance premiums (Stempelabgabe, StG) change by line of business, so the finance team must check them against the
| current law before relying on them. A policy stores its own rate, which overrides the preset.
*/

return [
    // Premiums are VAT exempt in both countries: IT art. 10 n. 2 D.P.R. 633/72, CH art. 21 para. 2 no. 18 LTVA.
    'vat_exemption' => [
        'IT' => 'ART_10_N_2_DPR_633_72',
        'CH' => 'ART_21_CPV_2_N_18_LIVA',
    ],

    // Tax kind charged on the net premium by jurisdiction.
    'tax_kind' => [
        'IT' => 'INSURANCE_TAX',
        'CH' => 'STAMP_DUTY',
    ],

    // Percent of the net premium, by jurisdiction and policy category.
    'tax_rates' => [
        'IT' => [
            'RCT_RCO' => 22.25,
            'PRODUCT_LIABILITY' => 22.25,
            'PROPERTY_ALL_RISKS' => 22.25,
            'ELECTRONICS' => 21.25,
            'CYBER_RISK' => 21.25,
            'FLEET_RCA_KASKO' => 12.50,
            'GOODS_IN_TRANSIT' => 2.50,
            'TRADE_CREDIT' => 12.50,
            'D_AND_O' => 21.25,
            'LAINF_UVG' => 2.50,
            'IGM_KTG' => 2.50,
            'OTHER' => 21.25,
        ],
        'CH' => [
            'RCT_RCO' => 5.00,
            'PRODUCT_LIABILITY' => 5.00,
            'PROPERTY_ALL_RISKS' => 5.00,
            'ELECTRONICS' => 5.00,
            'CYBER_RISK' => 5.00,
            'FLEET_RCA_KASKO' => 5.00,
            'GOODS_IN_TRANSIT' => 5.00,
            'TRADE_CREDIT' => 5.00,
            'D_AND_O' => 5.00,
            // Social insurance (UVG accident, daily sickness benefit) carries no stamp duty.
            'LAINF_UVG' => 0.00,
            'IGM_KTG' => 0.00,
            'OTHER' => 5.00,
        ],
    ],

    // Days before the cancellation notice deadline at which the renewal alerts fire, and the default notice period.
    'alert_thresholds' => [90, 60, 30],
    'default_notice_days' => 60,

    // Categories a fixed asset (property) and a vehicle must be covered by, for the uninsured asset detection.
    'coverage_categories' => [
        'fixed_asset' => ['PROPERTY_ALL_RISKS', 'ELECTRONICS', 'CYBER_RISK'],
        'vehicle' => ['FLEET_RCA_KASKO'],
        'site' => ['PROPERTY_ALL_RISKS', 'GOODS_IN_TRANSIT'],
    ],

    // Fixed asset statuses that need insurance cover.
    'insurable_asset_statuses' => ['active', 'in_service', 'capitalized', 'commissioned', 'impaired', 'revalued', 'under_maintenance'],

    // Revenue geographic zones: CH and IT stay apart, the other EU member states are one zone.
    'eu_countries' => ['AT', 'BE', 'BG', 'HR', 'CY', 'CZ', 'DK', 'EE', 'FI', 'FR', 'DE', 'GR', 'HU', 'IE', 'LV', 'LT', 'LU', 'MT', 'NL', 'PL', 'PT', 'RO', 'SK', 'SI', 'ES', 'SE'],
    'north_america_countries' => ['US', 'CA'],

    // Risk class of the payroll by the metadata key `risk_class` of the employee; employees without one are white collar.
    'default_risk_class' => 'WHITE_COLLAR',

    // Ledger accounts, created on first use with these codes.
    'accounts' => [
        'prepaid' => ['code' => '1850', 'name' => 'Risconti attivi assicurazioni', 'type' => 'asset', 'normal_balance' => 'debit'],
        'expense' => ['code' => '6310', 'name' => 'Premi assicurativi', 'type' => 'expense', 'normal_balance' => 'debit'],
        'payable' => ['code' => '2010', 'name' => 'Debiti vs compagnie di assicurazione', 'type' => 'liability', 'normal_balance' => 'credit'],
        'accrued_invoices' => ['code' => '2350', 'name' => 'Fatture da ricevere premi assicurativi', 'type' => 'liability', 'normal_balance' => 'credit'],
        'credit_notes_to_receive' => ['code' => '1360', 'name' => 'Note di credito da ricevere assicurazioni', 'type' => 'asset', 'normal_balance' => 'debit'],
        'claims_receivable' => ['code' => '1290', 'name' => 'Crediti vs assicurazioni per sinistri', 'type' => 'asset', 'normal_balance' => 'debit'],
        'reimbursements' => ['code' => '4850', 'name' => 'Risarcimenti assicurativi', 'type' => 'revenue', 'normal_balance' => 'credit'],
        'bank' => ['code' => '1100', 'name' => 'Banca c/c', 'type' => 'asset', 'normal_balance' => 'debit'],
    ],

    'claim_attachment_kinds' => ['photo', 'appraisal', 'invoice', 'authority_report', 'other'],
    'claim_attachment_max_kb' => 20480,
];
