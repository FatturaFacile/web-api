<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\SupplierCatalog\Domain\Enums\DiscountRuleType;

/**
 * Commercial terms of a supplier for a discount family, a manufacturer or a merchandise group: a cascade of up to three percentages or a
 * fixed net price, optionally with another price unit, valid in a date range.
 *
 * @property string $supplier_id
 * @property DiscountRuleType $rule_type
 * @property string $code
 * @property string|null $description
 * @property float $discount_1
 * @property float $discount_2
 * @property float $discount_3
 * @property float|null $net_override_price
 * @property int|null $multiplier_override
 * @property CarbonInterface|null $valid_from
 * @property CarbonInterface|null $valid_until
 * @property string $source
 * @property string|null $import_id
 * @property bool $is_active
 */
final class DiscountMatrix extends BaseEnterpriseModel
{
    protected $table = 'supplier_discount_matrices';

    protected function casts(): array
    {
        return [
            'rule_type' => DiscountRuleType::class,
            'discount_1' => 'float',
            'discount_2' => 'float',
            'discount_3' => 'float',
            'net_override_price' => 'float',
            'multiplier_override' => 'integer',
            'valid_from' => 'date',
            'valid_until' => 'date',
            'is_active' => 'boolean',
        ];
    }
}
