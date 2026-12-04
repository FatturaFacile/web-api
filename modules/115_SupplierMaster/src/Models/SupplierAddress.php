<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * A supplier address: headquarters, operational site, logistics / warehouse or billing.
 *
 * @property string $supplier_id
 * @property string $address_type
 * @property bool $is_primary
 */
final class SupplierAddress extends BaseEnterpriseModel
{
    protected $table = 'supplier_master_addresses';

    protected function casts(): array
    {
        return ['is_primary' => 'boolean'];
    }
}
