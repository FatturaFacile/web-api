<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Multi-echelon inventory optimization (Mod 235 / Issue #481)
|--------------------------------------------------------------------------
| The policy of the company (ABC / XYZ thresholds, service levels, ordering and holding costs) is data, kept in
| inventory_optimization_policies; this file only carries the technical constants of the engine.
*/

return [
    // Months of outbound history read for the seasonal indices (at least 24 so every calendar month is seen twice).
    'seasonality_history_months' => 24,

    // Cost of an internal transfer: this share of the ordering cost of a purchase order plus a handling rate on the value moved (percent).
    'transfer_fixed_cost_ratio' => 0.25,
    'transfer_handling_rate_pct' => 1.0,

    // Day of the month (03:40) the monthly recalculation runs for every active company.
    'schedule_day_of_month' => 1,

    // Rows of a page of the lists when the request does not say.
    'per_page' => 25,
    'max_per_page' => 200,
];
