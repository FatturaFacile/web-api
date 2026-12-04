<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Mod 237 — Dock scheduling and yard management (issue #483)
|--------------------------------------------------------------------------
| Defaults of the module; the grace period, the arrival tolerance and the lifetime of the carrier link are overridden per tenant
| (dock_scheduling_settings). The statutory reference is Art. 6-bis D.Lgs. 286/2005 (90 minutes of free loading / unloading time).
*/
return [
    // Minutes the carrier may stay in the yard before the demurrage risk starts (Art. 6-bis D.Lgs. 286/2005).
    'grace_period_minutes' => 90,

    // A carrier arriving more than this many minutes after the start of the booked slot is out of window.
    'late_arrival_tolerance_minutes' => 15,

    // Severity of the dwell time on the yard board: ok below `warning`, warning below `critical`, critical from there on.
    'thresholds' => ['warning' => 60, 'critical' => 85],

    // Lifetime of the self-booking link sent to the carrier.
    'booking_link_ttl_hours' => 72,

    // Waiting bays (piazzole) of the yard: P01 .. P12 unless the tenant has more.
    'waiting_bays' => ['prefix' => 'P', 'count' => 12],

    // Version of the safety instruction (D.Lgs. 81/08, SUVA) the driver acknowledges on the kiosk.
    'safety_rules_version' => 'DLGS81-SUVA-2026.1',

    // Languages of the carrier portal and of the gate kiosk.
    'languages' => ['it', 'de', 'fr', 'en', 'pl', 'ro'],

    // Personal protective equipment (DPI) the driver has to wear at the gate.
    'required_ppe' => ['hi_vis_vest', 'safety_shoes', 'helmet'],

    // Slot calculation of a dock without its own rules: base + pallets + parcels, clamped, rounded up to the grid.
    'default_slot_rules' => [
        'base_minutes' => 15,
        'minutes_per_pallet' => 2,
        'minutes_per_parcel' => 0.5,
        'min_slot_minutes' => 15,
        'max_slot_minutes' => 240,
        'grid_minutes' => 15,
    ],

    // Operating hours of a new dock: Monday to Friday, lunch break, no buffer between two trucks.
    'default_operating_hours' => [
        'weekly' => [
            '1' => ['open' => '07:00', 'close' => '18:00', 'breaks' => [['start' => '12:00', 'end' => '13:00']]],
            '2' => ['open' => '07:00', 'close' => '18:00', 'breaks' => [['start' => '12:00', 'end' => '13:00']]],
            '3' => ['open' => '07:00', 'close' => '18:00', 'breaks' => [['start' => '12:00', 'end' => '13:00']]],
            '4' => ['open' => '07:00', 'close' => '18:00', 'breaks' => [['start' => '12:00', 'end' => '13:00']]],
            '5' => ['open' => '07:00', 'close' => '18:00', 'breaks' => [['start' => '12:00', 'end' => '13:00']]],
            '6' => null,
            '7' => null,
        ],
        'buffer_minutes' => 5,
    ],

    // Days ahead of which the carrier portal offers slots.
    'portal_horizon_days' => 30,

    // Throttle (requests per minute and IP) of the public endpoints.
    'public_throttle' => 30,
];
