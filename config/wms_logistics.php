<?php

declare(strict_types=1);

/*
| Automatic cartonization, multi-order pallet consolidation and the live warehouse dashboard of the WMS (Epic 153).
*/
return [
    'cartonization' => [
        // Share of the inner volume of a carton that goods can really fill (voids between irregular items).
        'fill_factor_percent' => 85,
        // Units one proposal may spread over (a bigger order is packed by hand or split first).
        'max_units' => 3000,
    ],

    'pallets' => [
        // Container type of the pallets that are built (a pallet-like carrier of Enterprise\Wms ContainerType).
        'container_type' => 'euro_pallet',
        // Limits of one pallet when the request gives none: payload weight in kilograms, loaded height in centimeters.
        'max_weight_kg' => 800,
        'max_height_cm' => 180,
        // Share of the footprint of a layer that parcels can really cover.
        'layer_fill_percent' => 85,
    ],

    'dashboard' => [
        // Lots that expire within this many days are listed as expiring.
        'expiry_horizon_days' => 30,
        // Rows listed in each queue and alert box.
        'list_limit' => 10,
        // Expected inbound arrivals within this many days are queued.
        'inbound_horizon_days' => 14,
    ],
];
