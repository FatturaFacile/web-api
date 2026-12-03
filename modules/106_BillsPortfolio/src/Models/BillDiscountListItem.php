<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One effect of a bank presentation list with its bank terms. The exposure is what the effect draws on the castelletto until it is released.
 *
 * @property string $bill_discount_list_id
 * @property string $portfolio_effect_id
 * @property CarbonInterface $due_date
 * @property string $nominal_amount
 * @property string $exposure_amount
 * @property int $bank_days
 * @property string $interest_amount
 * @property string $commission_amount
 * @property string $net_amount
 * @property string $status
 * @property CarbonInterface|null $released_at
 */
final class BillDiscountListItem extends BaseEnterpriseModel
{
    public const string OPEN = 'OPEN';

    public const string SETTLED = 'SETTLED';

    public const string RETURNED = 'RETURNED';

    protected $table = 'bill_discount_list_items';

    protected function casts(): array
    {
        return [
            'due_date' => 'date',
            'released_at' => 'datetime',
            'bank_days' => 'integer',
            'nominal_amount' => 'decimal:2',
            'exposure_amount' => 'decimal:2',
            'interest_amount' => 'decimal:2',
            'commission_amount' => 'decimal:2',
            'net_amount' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<BillDiscountList, $this> */
    public function list(): BelongsTo
    {
        return $this->belongsTo(BillDiscountList::class, 'bill_discount_list_id');
    }

    /** @return BelongsTo<PortfolioEffect, $this> */
    public function effect(): BelongsTo
    {
        return $this->belongsTo(PortfolioEffect::class, 'portfolio_effect_id');
    }
}
