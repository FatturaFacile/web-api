<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Interest debit / credit note of a participant for a quarterly liquidation.
 *
 * @property string $liquidation_id
 * @property string $participant_id
 * @property string $creditor_numbers
 * @property string $debtor_numbers
 * @property string $credit_rate
 * @property string $debit_rate
 * @property string $credit_interest
 * @property string $debit_interest
 * @property string $net_interest
 * @property string $withholding_tax_amount
 * @property string $note_type
 * @property string $note_number
 * @property string $safe_harbour_status
 * @property array<string,mixed>|null $safe_harbour_detail
 */
final class CashPoolLiquidationLine extends BaseEnterpriseModel
{
    protected $table = 'fxh_cash_pool_liquidation_lines';

    protected function casts(): array
    {
        return [
            'creditor_numbers' => 'decimal:4',
            'debtor_numbers' => 'decimal:4',
            'credit_rate' => 'decimal:4',
            'debit_rate' => 'decimal:4',
            'credit_interest' => 'decimal:2',
            'debit_interest' => 'decimal:2',
            'net_interest' => 'decimal:2',
            'withholding_tax_amount' => 'decimal:2',
            'safe_harbour_detail' => 'array',
        ];
    }

    /** @return BelongsTo<CashPoolLiquidation, $this> */
    public function liquidation(): BelongsTo
    {
        return $this->belongsTo(CashPoolLiquidation::class, 'liquidation_id');
    }
}
