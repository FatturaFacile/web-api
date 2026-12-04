<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * An ETIM class of the supplier catalogues and the internal product category the articles of that class are filed under when
 * they are promoted to products.
 *
 * @property string $etim_class_code
 * @property string|null $etim_version
 * @property string $product_category_id
 * @property bool $is_active
 */
final class EtimCategoryMapping extends BaseEnterpriseModel
{
    protected $table = 'supplier_etim_category_mappings';

    protected function casts(): array
    {
        return ['is_active' => 'boolean'];
    }
}
