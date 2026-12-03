<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * A purchase order covered by an advance shipping notice; the receipt created for it is kept here.
 *
 * @property string $id
 * @property string $asn_id
 * @property string $purchase_order_id
 * @property string|null $purchase_receipt_id
 */
final class SupplierAsnOrder extends BaseEnterpriseModel
{
    protected $table = 'sp_asn_orders';
}
