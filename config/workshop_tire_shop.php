<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Workshop and tire shop vertical (Mod 124 / Issue #370)
|--------------------------------------------------------------------------
|
| Mechanic workshop and tire dealer (Switzerland and Italy). Every label of the vertical lives in the translation store (seeders
| WorkshopTireShopDictionarySeeder, keys workshopTireShop.*) and in lang/<locale>/workshop_tire_shop.php; nothing here is a user facing text.
| The inspection intervals, the tread thresholds and the VAT rates below are REFERENCE values: the workshop and its tax advisor must check them against the
| current regulation (Swiss MFK, Italian revisione MCTC, VAT rates) before relying on them. The PFU and vRG tariffs are in the database (reference data seeder).
*/

return [
    // Country of the company when the tenant has none (CH or IT).
    'default_country' => 'CH',

    // VAT rate (percent) by country and regime. The invoice lines of the work orders default to the standard rate of the company country.
    'vat' => [
        'CH' => ['standard' => 8.1, 'reduced' => 2.6, 'exempt' => 0.0],
        'IT' => ['standard' => 22.0, 'reduced' => 10.0, 'exempt' => 0.0],
    ],

    'currency' => ['CH' => 'CHF', 'IT' => 'EUR'],

    'tread' => [
        // Millimetres. Below the legal minimum is a danger; below the winter recommendation is a warning (winter and all season sets only).
        'legal_minimum_mm' => 1.6,
        'winter_recommended_mm' => 4.0,
    ],

    /*
     * Periodic inspection. `first_years` after the first registration, then the `then_years` intervals (the last one repeats).
     * CH passenger cars: MFK after 5 years, then 3, then every 2 (5-3-2). IT passenger cars: revisione MCTC after 4 years, then every 2 (4-2).
     * Commercial and special classes are configurable overrides (indicative: yearly).
     */
    'inspection' => [
        'CH' => [
            'passenger' => ['first_years' => 5, 'then_years' => [3, 2], 'rule' => 'ch_mfk_5_3_2'],
            'commercial' => ['first_years' => 1, 'then_years' => [1], 'rule' => 'ch_mfk_annual'],
            'special' => ['first_years' => 1, 'then_years' => [1], 'rule' => 'ch_mfk_annual'],
        ],
        'IT' => [
            'passenger' => ['first_years' => 4, 'then_years' => [2], 'rule' => 'it_revisione_4_2'],
            'commercial' => ['first_years' => 1, 'then_years' => [1], 'rule' => 'it_revisione_annual'],
            'special' => ['first_years' => 1, 'then_years' => [1], 'rule' => 'it_revisione_annual'],
        ],
    ],

    'deposit' => [
        // HG-2027-00001
        'prefix' => 'HG',
        'sequence_padding' => 5,
        // Sets a bin holds when the bin has no max_handling_units of its own.
        'default_bin_capacity_sets' => 2,
        // Zone and storage type preferred when a set is put away (bins of other zones are used when these are full).
        'preferred_zone_codes' => ['TIRE', 'TIRES', 'REIFEN', 'GOMME'],
    ],

    // Label printer (Zebra, ZPL II). Dots per millimetre: 8 for 203 dpi, 12 for 300 dpi.
    'label' => [
        'width_mm' => 100,
        'height_mm' => 50,
        'dots_per_mm' => 8,
    ],

    'campaign' => [
        // Days before the due date (inspection) or before the season switch (season) on which a customer is reminded.
        'inspection_windows' => [60, 30, 15],
        'season_windows' => [30, 15, 0],
        // Month-day on which the season starts: summer sets are brought out for the summer switch, winter sets for the winter switch.
        'season_switch' => ['summer_from' => '03-15', 'winter_from' => '10-01'],
        'channels' => ['email', 'sms', 'whatsapp'],
        'dispatch_driver' => env('WORKSHOP_TIRE_SHOP_DISPATCH_DRIVER', 'communication'),
        'booking_path' => '/workshop-tire-shop/booking',
        'link_token_ttl_days' => 120,
    ],

    'booking' => [
        'slot_minutes' => 30,
        'day_start' => '08:00',
        'day_end' => '18:00',
        // Minutes a booking of each bay type takes when the caller gives no duration.
        'default_duration_minutes' => ['mechanic' => 120, 'alignment' => 60, 'tire_change' => 45],
    ],

    /*
     * Vehicle registry and parts catalogue connectors. Drivers: local_mock (built in, deterministic data), tecdoc, eurotax, dat (stubs: they answer
     * only when credentials are configured and fall back to the built-in connector otherwise when `fallback_to_mock` is true).
     */
    'connectors' => [
        'registry' => [
            'driver' => env('WORKSHOP_TIRE_SHOP_REGISTRY_CONNECTOR', 'local_mock'),
            'fallback_to_mock' => (bool) env('WORKSHOP_TIRE_SHOP_REGISTRY_FALLBACK', true),
            'cache_ttl_days' => 30,
        ],
        'parts' => [
            'driver' => env('WORKSHOP_TIRE_SHOP_PARTS_CONNECTOR', 'local_mock'),
            'fallback_to_mock' => (bool) env('WORKSHOP_TIRE_SHOP_PARTS_FALLBACK', true),
        ],
        'tecdoc' => ['api_key' => env('TECDOC_API_KEY'), 'base_url' => env('TECDOC_BASE_URL', 'https://webservice.tecalliance.services')],
        'eurotax' => ['api_key' => env('EUROTAX_API_KEY'), 'base_url' => env('EUROTAX_BASE_URL')],
        'dat' => ['api_key' => env('DAT_API_KEY'), 'base_url' => env('DAT_BASE_URL')],
    ],
];
