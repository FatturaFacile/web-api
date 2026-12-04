<?php

declare(strict_types=1);

/**
 * Returnable transport items (Mod 234, Issue #480).
 *
 * tax_rate: VAT percentage written on the draft invoices of demurrage and buyout billings, per currency (Italy 22 %, Switzerland 8.1 %); the operator can change
 * the rate of a draft before it is invoiced. portal: expiry of the statement links sent to customers and carriers and the throttle of the public endpoints.
 */
return [
    'tax_rate' => [
        'default' => (float) env('RTI_TAX_RATE_DEFAULT', 22.0),
        'EUR' => (float) env('RTI_TAX_RATE_EUR', 22.0),
        'CHF' => (float) env('RTI_TAX_RATE_CHF', 8.1),
    ],
    'portal' => [
        'link_ttl_days' => (int) env('RTI_PORTAL_LINK_TTL_DAYS', 30),
        'throttle_per_minute' => (int) env('RTI_PORTAL_THROTTLE', 30),
    ],
];
