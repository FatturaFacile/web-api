<?php

declare(strict_types=1);

return [
    // Country used when the company has none.
    'default_country' => env('INDUSTRIAL_IOT_DEFAULT_COUNTRY', 'IT'),

    'ch' => [
        // Energy efficiency improvement agreed with EnAW / AEnEC (percent of the ex-ante kWh per unit).
        'enaw_target_reduction_pct' => (float) env('INDUSTRIAL_IOT_CH_ENAW_TARGET_PCT', 2.0),
    ],
];
