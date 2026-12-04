<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Supplier master, qualification and vendor rating (Mod 043 / Issue #339)
|--------------------------------------------------------------------------
| The labels of every document type, ESG question and status are translation keys served by the translation store
| (seeders SupplierMasterFrontendTranslations); this file only carries codes and rules.
*/

return [
    /*
     * Certification and document types per country. `required` documents must exist and be valid for the supplier to pass
     * the purchase order gate; `optional` ones are tracked only. `international` types apply to every country.
     */
    'document_types' => [
        'IT' => [
            'required' => ['durc', 'rc_insurance'],
            'optional' => ['visura_camerale', 'duvri'],
        ],
        'CH' => [
            'required' => ['suva_attestation', 'rc_insurance', 'betreibungsauszug'],
            'optional' => ['avs_attestation', 'commercial_register_extract'],
        ],
        'international' => [
            'required' => [],
            'optional' => ['iso_9001', 'iso_14001', 'iso_45001', 'custom'],
        ],
    ],

    /*
     * Months a document of the type stays valid when the issue date is known but the expiry date is not entered
     * (the Swiss debt enforcement register extract, Betreibungsauszug / Estratto Esecuzioni, is accepted for 3 months).
     */
    'default_validity_months' => [
        'betreibungsauszug' => 3,
    ],

    /*
     * Optional types a tenant can promote to required for the purchase order gate (ISO management system certificates are
     * optional by default); switch them on per environment or in the tenant configuration.
     */
    'tenant_mandatory_types' => [
        'iso_9001' => (bool) env('SUPPLIER_MASTER_ISO_9001_MANDATORY', false),
        'iso_14001' => (bool) env('SUPPLIER_MASTER_ISO_14001_MANDATORY', false),
        'iso_45001' => (bool) env('SUPPLIER_MASTER_ISO_45001_MANDATORY', false),
    ],

    /*
     * Supplier types that do not need the country certificates (the gate only checks status and rating for them).
     */
    'exempt_supplier_types' => ['professional_withholding'],

    'supplier_types' => ['goods', 'services', 'professional_withholding', 'transporter'],

    'address_types' => ['headquarters', 'operational', 'logistics', 'billing'],

    'contact_types' => ['commercial', 'administrative', 'accounting', 'logistics', 'quality'],

    'italy' => [
        'regimi_fiscali' => ['RF01', 'RF02', 'RF04', 'RF05', 'RF06', 'RF07', 'RF08', 'RF09', 'RF10', 'RF11', 'RF12', 'RF13', 'RF14', 'RF15', 'RF16', 'RF17', 'RF18', 'RF19'],
        'withholding_reason_codes' => ['A', 'B', 'C', 'D', 'E', 'G', 'H', 'I', 'L', 'L1', 'M', 'M1', 'M2', 'N', 'O', 'O1', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'V1', 'V2', 'W', 'X', 'Y', 'ZO'],
        'pension_fund_types' => ['TC01', 'TC02', 'TC03', 'TC04', 'TC05', 'TC06', 'TC07', 'TC08', 'TC09', 'TC10', 'TC11', 'TC12', 'TC13', 'TC14', 'TC15', 'TC16', 'TC17', 'TC18', 'TC19', 'TC20', 'TC21', 'TC22'],
    ],

    'switzerland' => [
        'avs_statuses' => ['registered', 'not_registered', 'exempt'],
        'suva_statuses' => ['insured', 'not_insured', 'exempt'],
        'vat_rates' => [8.1, 2.6, 3.8, 0.0],
    ],

    /*
     * Online registries: Zefix (Swiss federal commercial register, public REST service; the credentials are issued by the
     * Federal Office of Justice) and VIES (European Commission VAT validation, no credentials). Answers are cached.
     */
    'lookups' => [
        'cache_minutes' => (int) env('SUPPLIER_MASTER_LOOKUP_CACHE_MINUTES', 1440),
        'timeout_seconds' => (int) env('SUPPLIER_MASTER_LOOKUP_TIMEOUT', 8),
        'zefix' => [
            'base_url' => env('ZEFIX_BASE_URL', 'https://www.zefix.admin.ch/ZefixPublicREST/api/v1'),
            'username' => env('ZEFIX_USERNAME'),
            'password' => env('ZEFIX_PASSWORD'),
        ],
        'vies' => [
            'base_url' => env('VIES_BASE_URL', 'https://ec.europa.eu/taxation_customs/vies/rest-api'),
        ],
    ],

    /*
     * Roles of the company members that receive the certification expiry alerts and may grant a purchase order override.
     */
    'alert_roles' => ['owner', 'admin', 'accountant', 'purchasing', 'procurement_manager', 'cfo', 'compliance_officer'],
    'override_roles' => ['owner', 'admin', 'procurement_manager', 'cfo', 'compliance_officer'],
    'decision_roles' => ['owner', 'admin', 'procurement_manager', 'cfo', 'compliance_officer'],

    /*
     * Days a certification counts as "expiring soon" in lists and badges (the alert days of the settings drive the mails).
     */
    'expiring_soon_days' => 30,
];
