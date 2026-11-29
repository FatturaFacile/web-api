<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\PoolWellness\Domain\Enums\ContractStatus;
use Modules\PoolWellness\Domain\Enums\ContractTier;
use Modules\PoolWellness\Domain\Enums\ContractType;
use Modules\PoolWellness\Domain\Enums\VisitFrequency;

/**
 * Seasonal or annual maintenance contract: fixed all-inclusive price (chemicals included) or a base fee plus billable chemicals and spare parts.
 *
 * @property string $number
 * @property string $installation_id
 * @property string|null $customer_id
 * @property ContractType $contract_type
 * @property ContractTier $contract_tier
 * @property ContractStatus $status
 * @property int $season_year
 * @property Carbon $starts_on
 * @property Carbon $ends_on
 * @property string $price_net
 * @property string $vat_rate
 * @property string $currency
 * @property bool $includes_opening
 * @property bool $includes_winterizing
 * @property int $weekly_visits_count
 * @property VisitFrequency $visit_frequency
 * @property int $shock_treatments_included
 * @property bool $chemicals_included
 * @property bool $bills_extra_consumables
 * @property string|null $notes
 */
final class SeasonalContract extends BaseEnterpriseModel
{
    protected $table = 'pool_seasonal_contracts';

    protected function casts(): array
    {
        return [
            'contract_type' => ContractType::class,
            'contract_tier' => ContractTier::class,
            'status' => ContractStatus::class,
            'visit_frequency' => VisitFrequency::class,
            'season_year' => 'integer',
            'starts_on' => 'date:Y-m-d',
            'ends_on' => 'date:Y-m-d',
            'price_net' => 'decimal:2',
            'vat_rate' => 'decimal:2',
            'includes_opening' => 'boolean',
            'includes_winterizing' => 'boolean',
            'weekly_visits_count' => 'integer',
            'shock_treatments_included' => 'integer',
            'chemicals_included' => 'boolean',
            'bills_extra_consumables' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<Installation, $this>
     */
    public function installation(): BelongsTo
    {
        return $this->belongsTo(Installation::class, 'installation_id');
    }

    /**
     * @return HasMany<ServiceVisit, $this>
     */
    public function visits(): HasMany
    {
        return $this->hasMany(ServiceVisit::class, 'contract_id');
    }
}
