<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;

/**
 * Mod 234 (issue #480), table rti_demurrage_free_days_rules.
 *
 * @property string|null $rti_container_type_id
 * @property CounterpartyType $counterparty_type
 * @property string|null $counterparty_id
 * @property int $free_days
 * @property float $daily_demurrage_rate
 * @property int $grace_period_days
 * @property int|null $buyout_threshold_days
 * @property float|null $replacement_unit_price
 * @property string $currency
 * @property CarbonInterface|null $valid_from
 * @property CarbonInterface|null $valid_to
 * @property bool $is_active
 */
final class RtiDemurrageRule extends BaseEnterpriseModel
{
    protected $table = 'rti_demurrage_free_days_rules';

    protected function casts(): array
    {
        return [
            'counterparty_type' => CounterpartyType::class,
            'free_days' => 'integer',
            'daily_demurrage_rate' => 'float',
            'grace_period_days' => 'integer',
            'buyout_threshold_days' => 'integer',
            'replacement_unit_price' => 'float',
            'valid_from' => 'date',
            'valid_to' => 'date',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<RtiContainerType, $this>
     */
    public function type(): BelongsTo
    {
        return $this->belongsTo(RtiContainerType::class, 'rti_container_type_id');
    }
}
