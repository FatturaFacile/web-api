<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'List retrieved successfully.',
        'loaded' => 'Data retrieved successfully.',
        'simulated' => 'The scenario was recalculated.',
        'results_saved' => 'The scenario and its results were saved.',
        'plan_created' => 'The plan was created with its preset scenarios.',
        'plan_saved' => 'The plan was saved.',
        'plan_deleted' => 'The plan was deleted.',
        'opening_saved' => 'The opening balance sheet was saved.',
        'scenario_saved' => 'The scenario was saved.',
        'scenario_deleted' => 'The scenario was deleted.',
    ],
    'errors' => [
        'no_ledger_history' => 'The ledger has no posted entries: enter the opening balances manually.',
        'opening_required' => 'The opening balances are required.',
        'preset_not_deletable' => 'The preset scenarios cannot be deleted.',
        'range_order' => 'The first month of the override cannot come after its last month.',
        'write_required' => 'Saving a scenario needs write access to the financial planning module.',
        'unknown_driver' => 'The driver ":driver" does not exist.',
        'driver_out_of_range' => 'The driver ":driver" must be between :min and :max.',
    ],
];
