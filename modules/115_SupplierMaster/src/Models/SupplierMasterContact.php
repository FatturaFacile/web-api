<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * A typed contact of a supplier (commercial, administrative, accounting, logistics, quality).
 *
 * @property string $supplier_id
 * @property string $contact_type
 * @property string $name
 * @property string|null $email
 * @property bool $is_primary
 */
final class SupplierMasterContact extends BaseEnterpriseModel
{
    protected $table = 'supplier_master_contacts';

    protected function casts(): array
    {
        return ['is_primary' => 'boolean'];
    }
}
