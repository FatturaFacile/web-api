<?php

declare(strict_types=1);

/*
| Vertical lift module (VLM) gateways of the WMS. The endpoint of each lift is stored on its device record; here live the paths the
| gateway of each maker exposes and the words it uses for the state of a request, so a site with another gateway version changes
| configuration, not code. A device can override any value in its own `settings`.
*/
return [
    'timeout_seconds' => (int) env('WMS_VLM_TIMEOUT', 10),

    'vendors' => [
        'modula' => [
            'dispatch_path' => '/api/v1/trays/call',
            'status_path' => '/api/v1/requests/{reference}',
            'cancel_path' => '/api/v1/requests/{reference}/abort',
            'ping_path' => '/api/v1/health',
            'operations' => ['pick' => 'PICK', 'put_away' => 'PUTAWAY', 'inventory' => 'INVENTORY'],
            'statuses' => ['QUEUED' => 'dispatched', 'RUNNING' => 'in_progress', 'DONE' => 'completed', 'ERROR' => 'failed', 'ABORTED' => 'cancelled'],
        ],
        'kardex' => [
            'dispatch_path' => '/api/orders',
            'status_path' => '/api/orders/{reference}',
            'cancel_path' => '/api/orders/{reference}/cancel',
            'ping_path' => '/api/ping',
            'operations' => ['pick' => 'PICK', 'put_away' => 'STORE', 'inventory' => 'COUNT'],
            'statuses' => ['Waiting' => 'dispatched', 'Active' => 'in_progress', 'Finished' => 'completed', 'Failed' => 'failed', 'Cancelled' => 'cancelled'],
        ],
        'haenel' => [
            'dispatch_path' => '/rest/tasks',
            'status_path' => '/rest/tasks/{reference}',
            'cancel_path' => '/rest/tasks/{reference}',
            'ping_path' => '/rest/status',
            'operations' => ['pick' => 'RETRIEVE', 'put_away' => 'STORE', 'inventory' => 'INVENTORY'],
            'statuses' => ['OPEN' => 'dispatched', 'IN_PROGRESS' => 'in_progress', 'CONFIRMED' => 'completed', 'REJECTED' => 'failed', 'CANCELED' => 'cancelled'],
        ],
    ],
];
