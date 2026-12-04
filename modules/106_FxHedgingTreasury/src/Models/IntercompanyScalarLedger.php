<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Movement of the intercompany current account by value date (the basis of the Hamburg scalar statement).
 *
 * @property string $pool_id
 * @property string $participant_id
 * @property string|null $sweep_id
 * @property CarbonInterface $value_date
 * @property string $movement_amount
 * @property string $balance_after
 * @property string $entry_type
 */
final class IntercompanyScalarLedger extends BaseEnterpriseModel
{
    protected $table = 'fxh_cash_pool_scalar_entries';

    protected function casts(): array
    {
        return [
            'value_date' => 'date',
            'movement_amount' => 'decimal:2',
            'balance_after' => 'decimal:2',
        ];
    }
}
