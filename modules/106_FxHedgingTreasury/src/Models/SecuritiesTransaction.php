<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\FxHedgingTreasury\Domain\Enums\SecurityTransactionType;

/**
 * Movement of the securities ledger: buy, sell, coupon receipt, maturity redemption, year-end valuation.
 *
 * @property string $holding_id
 * @property SecurityTransactionType $transaction_type
 * @property CarbonInterface $trade_date
 * @property string $quantity
 * @property string $price
 * @property string $gross_amount
 * @property string $fees
 * @property string $accrued_interest
 * @property string $withholding_tax
 * @property string $net_amount
 * @property string $realized_pnl
 * @property string|null $notes
 */
final class SecuritiesTransaction extends BaseEnterpriseModel
{
    protected $table = 'fxh_securities_transactions';

    protected function casts(): array
    {
        return [
            'transaction_type' => SecurityTransactionType::class,
            'trade_date' => 'date',
            'quantity' => 'decimal:4',
            'price' => 'decimal:6',
            'gross_amount' => 'decimal:2',
            'fees' => 'decimal:2',
            'accrued_interest' => 'decimal:2',
            'withholding_tax' => 'decimal:2',
            'net_amount' => 'decimal:2',
            'realized_pnl' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<SecuritiesInvestmentPortfolio, $this> */
    public function holding(): BelongsTo
    {
        return $this->belongsTo(SecuritiesInvestmentPortfolio::class, 'holding_id');
    }
}
