<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\ProposalStatus;

/**
 * Repricing proposal raised when a price list stayed outside its FX corridor for the threshold of consecutive days; a commercial manager applies
 * it through the guided bulk update or dismisses it.
 *
 * @property string $currency_price_list_id
 * @property string $fx_corridor_rule_id
 * @property string $detected_spot_rate
 * @property string $reference_rate
 * @property string $deviation_pct
 * @property int $breach_days
 * @property ProposalStatus $status
 * @property string $proposed_new_fx_rate
 * @property string|null $reviewed_by_user_id
 * @property CarbonInterface|null $reviewed_at
 * @property CarbonInterface|null $notified_at
 */
final class FxCorridorBreachProposal extends BaseEnterpriseModel
{
    protected $table = 'fx_corridor_breach_proposals';

    protected function casts(): array
    {
        return [
            'detected_spot_rate' => 'decimal:6',
            'reference_rate' => 'decimal:6',
            'deviation_pct' => 'decimal:4',
            'breach_days' => 'integer',
            'status' => ProposalStatus::class,
            'proposed_new_fx_rate' => 'decimal:6',
            'reviewed_at' => 'datetime',
            'notified_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<CurrencyPriceList, $this> */
    public function priceList(): BelongsTo
    {
        return $this->belongsTo(CurrencyPriceList::class, 'currency_price_list_id');
    }

    /** @return BelongsTo<FxCorridorRule, $this> */
    public function rule(): BelongsTo
    {
        return $this->belongsTo(FxCorridorRule::class, 'fx_corridor_rule_id');
    }
}
