<?php

declare(strict_types=1);

/*
| Wave and batch picking optimization (Mod 056): geometry used when a bin has no measured coordinates, the weight of the
| vertical reach in the walking model, and the default packaging catalogue of the packing workbench.
*/
return [
    'routing' => [
        // Lateral distance between two neighbouring aisles, in meters.
        'aisle_pitch_m' => 3.0,
        // Length of one bay along the aisle, in meters.
        'bay_pitch_m' => 1.2,
        // Height of one shelf level, in meters.
        'level_pitch_m' => 0.45,
        // A meter of vertical reach costs this many meters of walking (bending and climbing is slower than walking).
        'vertical_weight' => 2.5,
        // Upper bound of the 2-opt improvement passes over a route.
        'max_two_opt_passes' => 25,
    ],

    'scale' => [
        // Seconds a bridge reading stays valid for the workbench.
        'reading_ttl_seconds' => 30,
        // Seconds the network scale is waited for.
        'tcp_timeout_seconds' => 2,
    ],

    // Packaging types offered by the workbench: tare weight in kilograms and inner dimensions in centimeters.
    'packaging' => [
        'BOX-S' => ['tare_kg' => 0.15, 'length_cm' => 25, 'width_cm' => 20, 'height_cm' => 10],
        'BOX-M' => ['tare_kg' => 0.30, 'length_cm' => 40, 'width_cm' => 30, 'height_cm' => 20],
        'BOX-L' => ['tare_kg' => 0.55, 'length_cm' => 60, 'width_cm' => 40, 'height_cm' => 40],
        'ENVELOPE' => ['tare_kg' => 0.05, 'length_cm' => 35, 'width_cm' => 25, 'height_cm' => 3],
        // Pallets are built by the pallet consolidation, never proposed by the cartonization.
        'PALLET' => ['tare_kg' => 25.0, 'length_cm' => 120, 'width_cm' => 80, 'height_cm' => 150, 'cartonizable' => false],
    ],

    // Company prefix of the SSCC-18 serial shipping container codes (GS1), when the company has none of its own.
    'sscc_company_prefix' => '0000000',
];
