<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Public administration invoicing, CIG / CUP traceability and NSO orders (Issue #285)
|--------------------------------------------------------------------------
| FatturaPA FPA12 to the public administration (Codice Univoco Ufficio of IPA), financial traceability (L. 136/2010), split payment (art. 17-ter DPR 633/72)
| and the NSO (Nodo Smistamento Ordini) healthcare orders. Every text of the feature lives in the translation seeders (group PA).
*/
return [
    // CUP is mandatory on every PA invoice unless a statutory exemption is recorded; set to false for suppliers that never serve public investment projects.
    'require_cup' => (bool) env('PA_REQUIRE_CUP', true),

    'ipa' => [
        // The registry is the local cache (table ipa_offices, loaded by `php artisan ipa:sync` or the import endpoint). The open data service is queried
        // only when it is enabled, and only for a code the cache does not know or whose data is older than `stale_days`.
        'remote_enabled' => (bool) env('IPA_REMOTE_ENABLED', false),
        'base_url' => env('IPA_BASE_URL', 'https://www.indicepa.gov.it/ipa-dati/api/3/action'),
        'resource_id' => env('IPA_RESOURCE_ID'),
        'auth_id' => env('IPA_AUTH_ID'),
        'timeout_seconds' => (int) env('IPA_TIMEOUT_SECONDS', 5),
        'stale_days' => (int) env('IPA_STALE_DAYS', 30),
        // While the registry cannot be reached, a customer verified within this number of days stays valid.
        'offline_grace_days' => (int) env('IPA_OFFLINE_GRACE_DAYS', 90),
    ],

    'nso' => [
        // Endpoint scheme of the supplier (PEPPOL): 9906 is the Italian Partita IVA.
        'supplier_scheme' => env('NSO_SUPPLIER_SCHEME', '9906'),
        // Shared secret (HMAC SHA-256 of the body, header X-Nso-Signature) of the webhook the PEPPOL access point calls.
        'webhook_secret' => env('NSO_WEBHOOK_SECRET'),
    ],
];
