<?php

declare(strict_types=1);

return [
    /*
    | Hourly cost of the labour booked on a work order when the assigned technician has no cost rate of its own (esm_service_technicians.hourly_cost_rate).
    */
    'default_hourly_labor_rate' => (float) env('CMMS_DEFAULT_HOURLY_LABOR_RATE', 0),
];
