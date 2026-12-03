<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\FxHedgingTreasury\Domain\Enums\LiquidationStatus;

/**
 * Quarterly liquidation of the intercompany interest of a pool (simulated or posted).
 *
 * @property string $pool_id
 * @property int $fiscal_year
 * @property int $quarter
 * @property CarbonInterface $period_start
 * @property CarbonInterface $period_end
 * @property LiquidationStatus $status
 * @property string $total_credit_interest
 * @property string $total_debit_interest
 * @property int $safe_harbour_breaches
 * @property string|null $journal_entry_id
 * @property CarbonInterface|null $posted_at
 */
final class CashPoolLiquidation extends BaseEnterpriseModel
{
    protected $table = 'fxh_cash_pool_liquidations';

    protected function casts(): array
    {
        return [
            'period_start' => 'date',
            'period_end' => 'date',
            'status' => LiquidationStatus::class,
            'fiscal_year' => 'integer',
            'quarter' => 'integer',
            'total_credit_interest' => 'decimal:2',
            'total_debit_interest' => 'decimal:2',
            'safe_harbour_breaches' => 'integer',
            'posted_at' => 'datetime',
        ];
    }

    /** @return HasMany<CashPoolLiquidationLine, $this> */
    public function lines(): HasMany
    {
        return $this->hasMany(CashPoolLiquidationLine::class, 'liquidation_id');
    }
}
