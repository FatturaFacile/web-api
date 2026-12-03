<?php

declare(strict_types=1);

return [
    'errors' => [
        'weights_must_sum_to_100' => 'The weights of the four KPIs must add up to exactly 100.',
        'weight_out_of_range' => 'Every weight must be between 0 and 100.',
        'thresholds_must_descend' => 'The thresholds must descend: tier A above tier B above tier C, all above 0 and tier A at most 100.',
        'window_out_of_range' => 'The rolling window must be between 1 and 60 months.',
    ],
    'validation' => [
        'weights_required' => 'The KPI weights are required.',
        'weight_required' => 'Every KPI needs a weight.',
        'weight_numeric' => 'A weight must be a number.',
        'weight_between' => 'A weight must be between 0 and 100.',
        'thresholds_required' => 'The tier thresholds are required.',
        'threshold_required' => 'Every tier needs a threshold.',
        'threshold_numeric' => 'A threshold must be a number.',
        'threshold_between' => 'A threshold must be between 0 and 100.',
        'window_integer' => 'The rolling window must be a whole number of months.',
        'window_between' => 'The rolling window must be between 1 and 60 months.',
    ],
    'tiers' => [
        'A' => ['name' => 'Class A', 'meaning' => 'Preferred / strategic supplier'],
        'B' => ['name' => 'Class B', 'meaning' => 'Qualified / standard supplier'],
        'C' => ['name' => 'Class C', 'meaning' => 'Conditional / under observation'],
        'BLOCKED' => ['name' => 'Blocked', 'meaning' => 'Score below the minimum or a critical compliance block'],
    ],
    'kpis' => [
        'delivery' => ['name' => 'Delivery punctuality (OTIF)', 'description' => 'Share of order lines delivered on time and in full against the promised date and quantity.'],
        'quality' => ['name' => 'Incoming goods quality', 'description' => 'Accepted share of the received goods after inspection, reduced by non-conformity reports (NCR).'],
        'price' => ['name' => 'Price competitiveness', 'description' => 'Ordered and invoiced prices against the price list and the purchase order.'],
        'compliance' => ['name' => 'Documents and compliance', 'description' => 'Share of the required documents that are approved and not expired.'],
    ],
    'hints' => [
        'WEAKEST_KPI' => 'The KPI that costs you the most points is ":kpi" (:value out of 100, :points_lost points lost).',
        'TIP_DELIVERY' => 'Deliver the promised quantity by the promised date, and confirm dates and quantities on the order.',
        'TIP_QUALITY' => 'Reduce rejected goods and non-conformity reports: check the goods before shipping.',
        'TIP_PRICE' => 'Invoice at the ordered unit price and keep your price list up to date.',
        'TIP_COMPLIANCE' => 'Upload the missing or expired documents and keep them valid.',
        'COMPLIANCE_BLOCKED' => 'Your dossier is blocked: the mandatory document ":document" is :reason.',
        'DOCUMENT_EXPIRING' => 'The document ":document" expires on :date (in :days days): upload the renewal.',
        'KEEP_UP' => 'No action needed: keep up the good work.',
    ],
    'reasons' => ['missing' => 'missing', 'rejected' => 'rejected', 'expired' => 'expired'],
    'notification' => [
        'downgraded' => [
            'subject' => 'Vendor rating dropped: :supplier',
            'body' => 'The vendor rating of :supplier changed from :previous to :tier (score :score).',
        ],
    ],
];
