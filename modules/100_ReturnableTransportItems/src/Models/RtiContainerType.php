<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\ReturnableTransportItems\Domain\Enums\BillingCycle;
use Modules\ReturnableTransportItems\Domain\Enums\ContainerCategory;
use Modules\ReturnableTransportItems\Domain\Enums\TrackingMode;

/**
 * Mod 234 (issue #480), table rti_container_types.
 *
 * @property string $code
 * @property string $name
 * @property ContainerCategory $category
 * @property TrackingMode $tracking_mode
 * @property string|null $pool_provider
 * @property float $replacement_value
 * @property float $deposit_amount
 * @property string $currency
 * @property int $default_free_days
 * @property float $default_daily_demurrage_rate
 * @property BillingCycle $billing_cycle
 * @property bool $requires_sanitation_on_return
 * @property int $max_uses_before_sanitation
 * @property bool $requires_periodic_inspection
 * @property int|null $inspection_interval_months
 * @property bool $is_active
 */
final class RtiContainerType extends BaseEnterpriseModel
{
    protected $table = 'rti_container_types';

    protected function casts(): array
    {
        return [
            'category' => ContainerCategory::class,
            'tracking_mode' => TrackingMode::class,
            'billing_cycle' => BillingCycle::class,
            'tare_weight_kg' => 'float',
            'capacity_liters' => 'float',
            'replacement_value' => 'float',
            'deposit_amount' => 'float',
            'default_free_days' => 'integer',
            'default_daily_demurrage_rate' => 'float',
            'requires_sanitation_on_return' => 'boolean',
            'max_uses_before_sanitation' => 'integer',
            'requires_periodic_inspection' => 'boolean',
            'inspection_interval_months' => 'integer',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return HasMany<RtiSerializedUnit, $this>
     */
    public function units(): HasMany
    {
        return $this->hasMany(RtiSerializedUnit::class, 'rti_container_type_id');
    }
}
