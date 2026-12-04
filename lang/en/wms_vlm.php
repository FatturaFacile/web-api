<?php

declare(strict_types=1);

return [
    'errors' => [
        'device_inactive' => 'The lift is switched off: no request can be sent to it.',
        'device_in_use' => 'The lift still has open requests: wait for them or cancel them first.',
        'zone_other_warehouse' => 'The zone does not belong to the warehouse of the lift.',
        'gateway_silent' => 'The gateway of the lift did not answer.',
        'gateway_failed' => 'The lift reported a failure.',
        'not_retryable' => 'A request that is :status cannot be sent again: only a failed one can.',
        'already_closed' => 'The request is already :status.',
        'cancel_refused' => 'The gateway of the lift refused to withdraw the request.',
    ],
];
