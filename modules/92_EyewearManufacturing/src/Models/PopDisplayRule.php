<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\EyewearManufacturing\Domain\Enums\PopDisplayType;

/**
 * Rule that gives point of sale material free of charge with a B2B order. Global rows (tenant_id null) are the standard rules.
 *
 * @property string $code
 * @property PopDisplayType $display_type
 * @property int $min_quantity
 * @property string|null $min_amount
 * @property int|null $min_distinct_models
 * @property int $free_units
 * @property string|null $product_id
 * @property bool $is_active
 */
final class PopDisplayRule extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'eyewear_pop_display_rules';

    protected function casts(): array
    {
        return [
            'display_type' => PopDisplayType::class,
            'min_quantity' => 'integer',
            'min_amount' => 'decimal:2',
            'min_distinct_models' => 'integer',
            'free_units' => 'integer',
            'is_active' => 'boolean',
        ];
    }
}
