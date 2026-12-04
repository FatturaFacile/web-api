<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\FxHedgingTreasury\Domain\Enums\DayCountConvention;
use Modules\FxHedgingTreasury\Domain\Enums\PoolingType;
use Modules\FxHedgingTreasury\Domain\Enums\PoolStatus;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourEnforcement;

/**
 * Group cash pool: header / master account of the holding, pooling technique, intercompany rate rules and liquidation schedule.
 *
 * @property string $group_holding_company_id
 * @property string $pool_code
 * @property string $pool_name
 * @property string $currency
 * @property string $header_master_account_id
 * @property PoolingType $pooling_type
 * @property string $target_balance_amount
 * @property array<string,mixed> $intercompany_lending_rate_rule
 * @property array<string,mixed> $intercompany_borrowing_rate_rule
 * @property DayCountConvention $day_count_convention
 * @property array<string,mixed>|null $quarter_liquidation_schedule
 * @property SafeHarbourEnforcement $safe_harbour_enforcement
 * @property PoolStatus $status
 */
final class GroupCashPoolStructure extends BaseEnterpriseModel
{
    protected $table = 'fxh_cash_pools';

    protected function casts(): array
    {
        return [
            'pooling_type' => PoolingType::class,
            'day_count_convention' => DayCountConvention::class,
            'safe_harbour_enforcement' => SafeHarbourEnforcement::class,
            'status' => PoolStatus::class,
            'target_balance_amount' => 'decimal:2',
            'intercompany_lending_rate_rule' => 'array',
            'intercompany_borrowing_rate_rule' => 'array',
            'quarter_liquidation_schedule' => 'array',
        ];
    }

    /** @return HasMany<GroupCashPoolParticipant, $this> */
    public function participants(): HasMany
    {
        return $this->hasMany(GroupCashPoolParticipant::class, 'pool_id');
    }
}
