<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'List retrieved successfully.',
        'loaded' => 'Data retrieved successfully.',
        'saved' => 'Saved.',
        'deleted' => 'Deleted.',
        'synced' => 'Drivers synced from the ERP.',
        'simulated' => 'BAB simulation completed.',
        'closed' => 'Period closed and analytical entries posted.',
        'computed' => 'ABC costs calculated.',
        'generated' => 'Valuation generated.',
    ],
    'errors' => [
        'reciprocal_matrix_singular' => 'The reciprocal matrix has no solution: the service centers pass their cost around in a closed loop with no outlet to production.',
        'period_already_closed' => 'The period :month/:year is already closed with this methodology.',
        'no_production_center' => 'At least one active direct production cost center is required.',
        'cost_center_cycle' => 'The chosen parent would create a cycle in the hierarchy.',
        'cost_center_has_children' => 'The cost center has child centers.',
        'cost_center_in_use' => 'The cost center appears in period results and cannot be deleted.',
        'global_driver_read_only' => 'The default drivers are read-only.',
        'matrix_self_allocation' => 'A center cannot allocate costs to itself.',
        'run_not_found' => 'No BAB run found for the period.',
        'valuation_not_found' => 'No valuation generated for the period.',
        'unsupported_export_format' => 'Unsupported export format.',
        'invalid_export_request' => 'Year, month, methodology and format (csv, xlsx, pdf, json) are required.',
    ],
    'enums' => [
        'item_type' => [
            'WIP_SEMILAVORATO' => 'Work in process (WIP)',
            'FINISHED_GOOD' => 'Finished good',
        ],
    ],
    'export' => [
        'product_label' => 'Item',
        'item_type' => 'Type',
        'quantity' => 'Quantity',
        'completion_percentage' => 'Completion %',
        'direct_cost_component' => 'Direct component',
        'indirect_industrial_overhead_component' => 'Capitalized industrial overhead',
        'excluded_sub_activity_cost' => 'Sub-activity cost (excluded)',
        'excluded_admin_commercial_cost' => 'Administrative and commercial cost (excluded)',
        'unit_valuation' => 'Unit value',
        'total_valuation' => 'Total value',
        'title_IT_OIC13' => 'OIC 13 inventory valuation — :month/:year',
        'title_CH_BAB_FER' => 'CO / Swiss GAAP FER inventory valuation (Herstellkosten) — :month/:year',
    ],
];
