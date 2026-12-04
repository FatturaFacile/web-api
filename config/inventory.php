<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Inventory
|--------------------------------------------------------------------------
|
| adjustment_approval_threshold: the absolute net value (in the company currency) above which a manual inventory
| adjustment or the differences of a physical count wait for the INVENTORY_WRITE_OFF_APPROVAL workflow instead of being
| posted at once. It is the value the module has always used; it is an internal control setting of the company, not a
| legal value, and can be changed per installation with INVENTORY_ADJUSTMENT_APPROVAL_THRESHOLD.
|
*/

return [
    'adjustment_approval_threshold' => (string) env('INVENTORY_ADJUSTMENT_APPROVAL_THRESHOLD', '500.00'),

    /*
    | auto_reserve_on_approval: an approved sales order reserves its stock in the primary warehouse (FEFO / FIFO per
    | item, honouring the customer's minimum shelf life) as soon as the approval is committed. What the warehouse cannot
    | cover is recorded as a shortfall of the order; the approval itself is never affected.
    */
    'auto_reserve_on_approval' => (bool) env('INVENTORY_AUTO_RESERVE_ON_APPROVAL', true),
];
