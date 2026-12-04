<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\TransferPricing\Domain\Enums\InternalPricingRule;

/**
 * Goods or services one center hands to another of the same company, priced at standard cost or at the internal transfer price.
 *
 * @property string $from_center_id
 * @property string $to_center_id
 * @property CarbonInterface $transfer_date
 * @property string $description
 * @property string $quantity
 * @property string $unit_cost
 * @property InternalPricingRule $pricing_rule
 * @property string $markup_pct
 * @property string $standard_cost_amount
 * @property string $amount
 * @property string $currency
 * @property string|null $reference
 */
final class InternalTransfer extends BaseEnterpriseModel
{
    protected $table = 'rc_internal_transfers';

    protected function casts(): array
    {
        return [
            'transfer_date' => 'date',
            'pricing_rule' => InternalPricingRule::class,
            'quantity' => 'decimal:4',
            'unit_cost' => 'decimal:4',
            'markup_pct' => 'decimal:4',
            'standard_cost_amount' => 'decimal:2',
            'amount' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<ResponsibilityCenter, $this> */
    public function fromCenter(): BelongsTo
    {
        return $this->belongsTo(ResponsibilityCenter::class, 'from_center_id');
    }

    /** @return BelongsTo<ResponsibilityCenter, $this> */
    public function toCenter(): BelongsTo
    {
        return $this->belongsTo(ResponsibilityCenter::class, 'to_center_id');
    }
}
