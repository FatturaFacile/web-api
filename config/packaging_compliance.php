<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Packaging, returnable containers and environmental contributions (Mod 151 / Issue #397)
|--------------------------------------------------------------------------
|
| CONAI contribution (Italy), SWICO / SENS / INOBAT / VetroSwiss advance recycling fees (Switzerland), returnable container deposits and the periodic
| declarations. Every text of the module lives in the translation store (seeders PackagingComplianceTranslationsSeeder, group PKG, and the frontend
| dictionary) in it / de / fr / en. The seeded tariffs and the status rules are REFERENCE values taken as a starting point: they must be checked against the
| CONAI circulars and the SWICO / SENS / INOBAT / VetroSwiss tariff lists in force before they are relied on; a company can override any of them.
*/

return [
    // Standard VAT rate (percent) applied to an unreturned container that becomes a taxable sale.
    'vat' => [
        'IT' => env('PACKAGING_VAT_IT', '22'),
        'CH' => env('PACKAGING_VAT_CH', '8.1'),
    ],

    // Display mode forced for every customer of a country (itemized | legend); null keeps the default of the customer status.
    'display_mode' => [
        'IT' => null,
        'CH' => null,
    ],

    'declarations' => [
        'csv_delimiter' => ';',
    ],

    // Unreturned containers are reconciled every day at this time (console packaging:reconcile-unreturned-containers).
    'reconcile_at' => env('PACKAGING_RECONCILE_AT', '03:10'),
];
