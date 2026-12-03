<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FxHedgingTreasury\Domain\Services\SecuritiesMath;
use Modules\FxHedgingTreasury\Models\SecuritiesInvestmentPortfolio;

/**
 * Securities position.
 *
 * @mixin SecuritiesInvestmentPortfolio
 */
final class SecuritiesHoldingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'company_id' => $this->company_id,
            'custody_bank_account_id' => $this->custody_bank_account_id,
            'isin_code' => $this->isin_code,
            'security_name' => $this->security_name,
            'issuer_name' => $this->issuer_name,
            'currency' => $this->currency,
            'asset_class' => $this->asset_class->value,
            'quantity_nominal' => $this->quantity_nominal,
            'average_purchase_price' => $this->average_purchase_price,
            'current_market_price' => $this->current_market_price,
            'price_date' => $this->price_date?->toDateString(),
            'accrued_coupon_rateo' => $this->accrued_coupon_rateo,
            'coupon_rate' => $this->coupon_rate === null ? null : (string) $this->coupon_rate,
            'coupon_frequency' => $this->coupon_frequency,
            'purchase_date' => $this->purchase_date?->toDateString(),
            'maturity_date' => $this->maturity_date?->toDateString(),
            'unrealized_pnl' => $this->unrealized_pnl,
            'realized_pnl' => $this->realized_pnl,
            'income_received' => $this->income_received,
            'status' => $this->status,
            'created_at' => $this->created_at?->toIso8601String(),
            'market_value' => SecuritiesMath::amount($this->asset_class, (string) $this->quantity_nominal, (string) $this->current_market_price),
        ];
    }
}
