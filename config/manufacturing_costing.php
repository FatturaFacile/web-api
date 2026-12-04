<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Manufacturing costing (Mod 067)
|--------------------------------------------------------------------------
|
| Reference parameters of the standard cost rollup, the order settlement and the statutory WIP valuation. Every value is an assumption to be confirmed by
| the controller of the company: the excluded non-production rate only measures the general, administrative and commercial expenses that the statutory
| standards keep out of inventory, it never enters a valuation.
|
*/

return [
    // Valuation of the finished goods of an order when the order does not choose one: standard_cost or actual_cost.
    'default_valuation_method' => env('MANUFACTURING_COSTING_VALUATION_METHOD', 'standard_cost'),

    // Share of the production cost that general, administrative and commercial expenses would add (tracked separately, excluded from inventory).
    'excluded_non_production_rate' => (float) env('MANUFACTURING_COSTING_EXCLUDED_RATE', 0.08),

    // Maximum number of exploded tree nodes stored for one rollup version.
    'max_tree_nodes' => 20000,

    'standards' => [
        // Italy: OIC 13 (inventories) and art. 92 TUIR: direct and reasonably attributable indirect production costs; no G&A, selling or idle capacity.
        'italian_oic13_tuir' => [
            'legal_basis' => 'OIC 13 / art. 92 TUIR',
            'include_indirect_overhead' => true,
        ],
        // Switzerland: art. 960c CO and Swiss GAAP FER 17: acquisition or production cost, lower of cost and net realizable value.
        'swiss_co_fer17' => [
            'legal_basis' => 'Art. 960c CO / Swiss GAAP FER 17',
            'include_indirect_overhead' => true,
        ],
    ],
];
