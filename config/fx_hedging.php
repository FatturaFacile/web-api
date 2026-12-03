<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| FX hedging, securities and group cash pooling (Mod 166 / Issue #412)
|--------------------------------------------------------------------------
| Reference values used when no market data / policy is stored for the tenant. Rates are percentages p.a. (decimal strings).
*/
return [
    // Simple annual money-market rates per currency: the interest-rate-parity fallback of the forward curve and the discount rate of the MtM.
    'interest_rates' => [
        'CHF' => '0.50',
        'EUR' => '2.00',
        'USD' => '4.00',
        'GBP' => '4.00',
    ],

    // Hedge-ratio policy (percent of the net exposure covered by active hedging instruments).
    'hedge_policy' => [
        'min_ratio' => '60',
        'max_ratio' => '100',
    ],

    // Dollar-offset corridor used as a documentation test of the hedging relationship.
    'effectiveness' => [
        'low' => '80',
        'high' => '125',
    ],

    'sensitivity_presets' => ['-5', '-1', '1', '5'],

    'ch' => [
        // Swiss withholding tax (Verrechnungssteuer / Imposta preventiva) on a hidden profit distribution (geldwerte Leistung).
        'withholding_tax_rate' => '35',
        // Tolerance (percentage points) below which a deviation from the safe harbour rate is still accepted (rounding of the circular).
        'safe_harbour_tolerance' => '0.0000',
        // Withholding tax on interest of Swiss-source securities (Verrechnungssteuer, refundable).
        'securities_interest_withholding' => '35',
    ],

    'it' => [
        // Deferred taxes on the cash flow hedge reserve (OIC 32: the reserve is shown net of the tax effect). IRES rate.
        'reserve_deferred_tax_rate' => '24.00',
        // Withholding on interest of securities (art. 26 DPR 600/73, D.Lgs. 239/1996, D.Lgs. 461/1997): government bonds 12.5%, others 26%.
        'securities_interest_withholding' => [
            'government_bond' => '12.50',
            'time_deposit' => '26.00',
            'corporate_bond' => '26.00',
            'money_market_fund' => '26.00',
            'equity' => '26.00',
        ],
        // Interest paid on intercompany financing: to residents none; to non-residents 26% (art. 26 c.5 bis DPR 600/73), nil under the
        // EU Interest and Royalties Directive / EU-CH agreement for associated companies (holding of at least 25% for one year).
        'intercompany_interest_withholding' => [
            'resident' => '0.00',
            'non_resident' => '26.00',
            'non_resident_associated' => '0.00',
        ],
    ],
];
