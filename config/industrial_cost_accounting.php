<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Industrial cost accounting (Mod 148 / Issue #394)
|--------------------------------------------------------------------------
*/

return [
    // Overhead of administration, sales and R&D as a percentage of the industrial cost (Verwaltungs- und Vertriebsgemeinkosten; outside the OIC 13 inventory).
    'admin_overhead_rate_pct' => (float) env('INDUSTRIAL_COST_ADMIN_OVERHEAD_PCT', 8.0),
    // A batch whose ABC contribution margin 3 falls below this percentage of the revenue (and below the traditional margin) is flagged as margin eroding.
    'low_volume_margin_threshold_pct' => (float) env('INDUSTRIAL_COST_LOW_MARGIN_PCT', 5.0),
];
