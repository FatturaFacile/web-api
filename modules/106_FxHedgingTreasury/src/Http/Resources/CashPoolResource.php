<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FxHedgingTreasury\Domain\Services\RateRuleCalculator;
use Modules\FxHedgingTreasury\Models\GroupCashPoolStructure;

/**
 * Group cash pool.
 *
 * @mixin GroupCashPoolStructure
 */
final class CashPoolResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'group_holding_company_id' => $this->group_holding_company_id,
            'pool_code' => $this->pool_code,
            'pool_name' => $this->pool_name,
            'currency' => $this->currency,
            'header_master_account_id' => $this->header_master_account_id,
            'pooling_type' => $this->pooling_type->value,
            'target_balance_amount' => $this->target_balance_amount,
            'intercompany_lending_rate_rule' => $this->intercompany_lending_rate_rule,
            'intercompany_borrowing_rate_rule' => $this->intercompany_borrowing_rate_rule,
            'day_count_convention' => $this->day_count_convention->value,
            'quarter_liquidation_schedule' => $this->quarter_liquidation_schedule,
            'safe_harbour_enforcement' => $this->safe_harbour_enforcement->value,
            'status' => $this->status->value,
            'created_at' => $this->created_at?->toIso8601String(),
            'lending_rate' => RateRuleCalculator::effective($this->intercompany_lending_rate_rule),
            'borrowing_rate' => RateRuleCalculator::effective($this->intercompany_borrowing_rate_rule),
        ];
    }
}
