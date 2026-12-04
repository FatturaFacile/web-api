<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\GoodsReceiving\Enums\EnforcementMode;
use Modules\GoodsReceiving\Enums\ToleranceScope;

/**
 * Delivery tolerance of a scope (tenant default, supplier, item or order line) and what an out-of-tolerance delivery does.
 *
 * @property string $id
 * @property ToleranceScope $scope_type
 * @property string|null $scope_id
 * @property string $over_delivery_tolerance_pct
 * @property string $under_delivery_tolerance_pct
 * @property EnforcementMode $enforcement_mode
 */
final class ToleranceSetting extends BaseEnterpriseModel
{
    protected $table = 'goods_receiving_tolerance_settings';

    protected function casts(): array
    {
        return [
            'scope_type' => ToleranceScope::class,
            'enforcement_mode' => EnforcementMode::class,
            'over_delivery_tolerance_pct' => 'decimal:2',
            'under_delivery_tolerance_pct' => 'decimal:2',
        ];
    }
}
