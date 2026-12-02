<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\FxHedgingTreasury\Domain\Enums\SweepDirection;
use Modules\FxHedgingTreasury\Domain\Enums\SweepStatus;

/**
 * Daily sweep journal entry of a participant: physical transfer to or from the master account (or the virtual offset).
 *
 * @property string $pool_id
 * @property string $participant_id
 * @property string $run_id
 * @property CarbonInterface $sweep_date
 * @property SweepStatus $status
 * @property SweepDirection $direction
 * @property bool $is_virtual
 * @property string $balance_before
 * @property string $transfer_amount
 * @property string $balance_after
 * @property string|null $applied_rate
 * @property string $safe_harbour_status
 */
final class DailySweepJournalEntry extends BaseEnterpriseModel
{
    protected $table = 'fxh_cash_pool_sweeps';

    protected function casts(): array
    {
        return [
            'sweep_date' => 'date',
            'status' => SweepStatus::class,
            'direction' => SweepDirection::class,
            'is_virtual' => 'boolean',
            'balance_before' => 'decimal:2',
            'transfer_amount' => 'decimal:2',
            'balance_after' => 'decimal:2',
            'applied_rate' => 'decimal:4',
        ];
    }
}
