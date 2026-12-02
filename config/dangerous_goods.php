<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Dangerous goods (Mod 236 / Issue #482)
|--------------------------------------------------------------------------
|
| ADR / SDR / RID transport of dangerous goods, the 1,000 point rule (ADR 1.1.3.6), mixed loading (ADR 7.5.2), the UFI / OPChim product data and the tracked
| dispatch of the safety data sheets (REACH art. 31, OPChim art. 53-55). Every text of the module lives in the translation store (seeders
| AdrReachSdsTranslationsSeeder, group ADR, and the frontend dictionary) in it / de / fr / en.
| The multipliers, the tunnel hierarchy and the seeded UN catalogue and compatibility rules are REFERENCE values taken as a starting point: the dangerous
| goods safety adviser (DGSA / consulente ADR) must check them against the ADR edition in force before relying on them.
*/

return [
    'points' => [
        // ADR 1.1.3.6.4: the exemption holds up to and including this value, the full ADR applies above it.
        'threshold' => 1000,
        // ADR 1.1.3.6.3 multipliers by transport category. Category 0 has no multiplier: any quantity triggers the full ADR.
        'multipliers' => [1 => 50, 2 => 3, 3 => 1, 4 => 0],
        // ADR 3.4.13: a transport unit with limited quantities above this gross mass (kg) needs the orange plates.
        'limited_quantity_gross_limit_kg' => 8000,
        // Gross mass of a limited quantity line as a multiple of its net mass (packaging weight).
        'limited_quantity_gross_factor' => 1.0,
    ],

    // Most to least restrictive tunnel restriction code (ADR 1.9.5): the load takes the most restrictive code of its lines.
    'tunnel_hierarchy' => ['B', 'B/C', 'B/D', 'B/E', 'C', 'C/D', 'C/E', 'D', 'D/E', 'E', '-'],

    'languages' => ['it', 'de', 'fr', 'en'],

    'sds' => [
        // A new active revision goes to every B2B customer that bought the product within this number of months.
        'redispatch_months' => 12,
        // Private disk of the PDF files (falls back to filesystems.private_disk, then the default disk).
        'disk' => env('DANGEROUS_GOODS_SDS_DISK'),
        'max_file_kilobytes' => 20480,
        // Customers of these countries receive the sheet on their PEC address when they have one.
        'pec_countries' => ['IT'],
        'queue' => env('DANGEROUS_GOODS_SDS_QUEUE'),
    ],
];
