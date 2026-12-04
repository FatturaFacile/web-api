<?php

declare(strict_types=1);

return [
    /*
    |--------------------------------------------------------------------------
    | Total Cost of Ownership (Mod 045 bid comparison)
    |--------------------------------------------------------------------------
    | Annual cost of capital (percent) used to price payment terms, and the
    | reference payment term (days) that bids are compared against. A supplier
    | granting more days than the reference lowers its TCO (financing benefit);
    | fewer days raise it.
    */
    'cost_of_capital_annual_percent' => (float) env('RFQ_COST_OF_CAPITAL_ANNUAL_PERCENT', 8.0),
    'reference_payment_terms_days' => (int) env('RFQ_REFERENCE_PAYMENT_TERMS_DAYS', 30),
];
