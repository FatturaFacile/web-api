<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * @property string $id
 * @property string $asn_id
 * @property string $purchase_order_id
 * @property string $purchase_order_line_id
 * @property string $quantity_shipped
 * @property string|null $batch_number
 * @property Carbon|null $expiry_date
 * @property string|null $package_reference
 */
final class SupplierAsnLine extends BaseEnterpriseModel
{
    protected $table = 'sp_asn_lines';

    protected function casts(): array
    {
        return ['expiry_date' => 'date'];
    }
}
