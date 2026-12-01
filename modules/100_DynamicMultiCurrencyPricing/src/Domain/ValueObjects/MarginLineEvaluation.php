<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\ValueObjects;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\MarginLineStatus;

/**
 * Result of the margin protection check of one sales line: the net selling price, the purchase cost with the spot rate that converted it into the
 * selling currency, the margin that gives and the minimum it is measured against (with the level of the hierarchy that defined the minimum).
 */
final readonly class MarginLineEvaluation
{
    public function __construct(
        public MarginLineStatus $status,
        public ?string $lineId = null,
        public ?string $productId = null,
        public string $currency = '',
        public ?string $netSellingPrice = null,
        public ?string $purchaseCostOriginal = null,
        public ?string $purchaseCurrency = null,
        public ?string $spotRate = null,
        public ?string $spotRateDate = null,
        public ?string $spotRateSource = null,
        public ?string $convertedCost = null,
        public ?string $marginPercent = null,
        public ?string $requiredMinMarginPercent = null,
        public ?string $thresholdSource = null,
        public ?string $costBasis = null,
        public ?string $reason = null,
    ) {}

    public function isBreached(): bool
    {
        return $this->status === MarginLineStatus::BREACHED;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'line_id' => $this->lineId,
            'product_id' => $this->productId,
            'margin_status' => $this->status->value,
            'currency' => $this->currency,
            'net_selling_price' => $this->netSellingPrice,
            'purchase_cost_original' => $this->purchaseCostOriginal,
            'purchase_currency' => $this->purchaseCurrency,
            'spot_fx_rate' => $this->spotRate,
            'spot_fx_rate_date' => $this->spotRateDate,
            'spot_fx_rate_source' => $this->spotRateSource,
            'converted_purchase_cost' => $this->convertedCost,
            'calculated_margin_pct' => $this->marginPercent,
            'required_min_margin_pct' => $this->requiredMinMarginPercent,
            'threshold_source' => $this->thresholdSource,
            'cost_basis' => $this->costBasis,
            'reason' => $this->reason,
        ];
    }
}
