<?php

declare(strict_types=1);

return [
    /*
    | Employee commuting (GHG Protocol Scope 3 category 7) has no source document: it is estimated from the active
    | headcount of the HR module with these configurable commuting profiles. The shares are fractions of the employees.
    */
    'commuting' => [
        'average_one_way_km' => (float) env('ESG_COMMUTE_ONE_WAY_KM', 12),
        'working_days_per_year' => (int) env('ESG_COMMUTE_WORKING_DAYS', 220),
        'shares' => [
            'car' => (float) env('ESG_COMMUTE_CAR_SHARE', 0.65),
            'transit' => (float) env('ESG_COMMUTE_TRANSIT_SHARE', 0.25),
        ],
    ],

    /*
    | Travel legs (flights, trains) carry the booked cost but no distance: the distance is estimated from the cost with an
    | average fare per km, and the entry is flagged as estimated data.
    */
    'travel_estimation' => [
        'flight_cost_per_km' => (float) env('ESG_FLIGHT_COST_PER_KM', 0.11),
        'train_cost_per_km' => (float) env('ESG_TRAIN_COST_PER_KM', 0.14),
        'long_haul_threshold_km' => (int) env('ESG_LONG_HAUL_KM', 3700),
    ],
];
