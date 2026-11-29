<?php

declare(strict_types=1);

return [
    'adjustment' => [
        'approve_only_pending' => 'The adjustment is :status: only a pending adjustment can be approved.',
        'reject_only_pending' => 'The adjustment is :status: only a pending adjustment can be rejected.',
        'managed_by_count_approvals' => 'This adjustment carries the differences of a physical count and is decided through the approval levels of that count.',
    ],
    'lot_restricted_status' => 'Lot :lot is in [:status] status and cannot be picked, moved, consumed or shipped.',
    'lot_expired' => 'Lot :lot has expired and cannot be picked, moved, consumed or shipped.',
    'serial_restricted_status' => 'Serial number :serial is in [:status] status and cannot be picked, moved, consumed or shipped.',
    'lot_tracking_required' => 'Lot number is mandatory for tracked item :sku.',
    'serial_tracking_required' => 'Serial number is mandatory for serialized item :sku.',
    'lot_cycle_detected' => 'A lot cannot be a component of itself, directly or through other lots.',
];
