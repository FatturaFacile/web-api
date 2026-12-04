<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Data;

/**
 * Outcome of a royalty statement calculation.
 */
final readonly class RoyaltyResult
{
    /**
     * @param  list<array{tier: int, from: float, to: float|null, base: float, rate_percent: float|null, fixed_unit_amount: float|null, amount: float}>  $tierBreakdown
     */
    public function __construct(
        public float $grossSales,
        public float $deductions,
        public float $netBase,
        public float $units,
        public array $tierBreakdown,
        public float $calculatedRoyalty,
        public float $advanceRecouped,
        public float $netAfterRecoupment,
        public float $guaranteeTarget,
        public float $guaranteeShortfall,
        public float $totalGross,
        public float $withholdingRate,
        public float $withholdingAmount,
        public float $netSettlement,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'gross_sales_amount' => $this->grossSales,
            'deductions_amount' => $this->deductions,
            'net_royalty_base_amount' => $this->netBase,
            'units_sold' => $this->units,
            'tier_breakdown' => $this->tierBreakdown,
            'calculated_royalty_amount' => $this->calculatedRoyalty,
            'advance_recouped_amount' => $this->advanceRecouped,
            'net_royalty_after_recoupment' => $this->netAfterRecoupment,
            'minimum_guarantee_target' => $this->guaranteeTarget,
            'minimum_guarantee_shortfall_amount' => $this->guaranteeShortfall,
            'total_payable_or_receivable_gross' => $this->totalGross,
            'withholding_tax_rate' => $this->withholdingRate,
            'withholding_tax_amount' => $this->withholdingAmount,
            'net_settlement_amount' => $this->netSettlement,
        ];
    }
}
