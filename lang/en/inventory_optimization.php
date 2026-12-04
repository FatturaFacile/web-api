<?php

declare(strict_types=1);

return [
    'messages' => [
        'ok' => 'Operation successful',
        'policy_saved' => 'The optimization policy was saved.',
        'recalculated' => 'The inventory optimization was recalculated.',
        'transfer_approved' => 'The transfer was approved and the transfer order was created.',
        'transfer_rejected' => 'The transfer suggestion was rejected: the quantity stays on the purchase order suggestion.',
        'transfers_bulk_approved' => 'The selected transfer suggestions were processed.',
        'simulated' => 'The simulation was calculated. The policy was not changed.',
        'simulation_applied' => 'The simulated service levels were applied to the policy.',
    ],
    'errors' => [
        'transfer_not_pending' => 'Only a pending transfer suggestion can be decided (it is :status).',
        'source_stock_insufficient' => 'The source warehouse no longer has the stock: :available available, :requested requested.',
        'warehouse_unknown' => 'The source or destination warehouse of the suggestion no longer exists.',
        'transfer_suggestion_unknown' => 'The transfer suggestion does not exist.',
        'transfer_order_refused' => 'The transfer order could not be created for this suggestion.',
        'abc_shares_invalid' => 'The A, B and C shares must add up to 100 %.',
    ],
];
