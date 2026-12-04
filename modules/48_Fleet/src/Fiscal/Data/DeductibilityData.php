<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal\Data;

/**
 * VAT and direct tax treatment of an expense: the VAT that stays a cost, and the cost that the direct tax allows.
 */
final readonly class DeductibilityData
{
    public function __construct(
        public string $deductibleVatPercent,
        public string $nonDeductibleVatAmount,
        public string $deductibleCostPercent,
        public string $deductibleCostAmount,
        public string $capRatio = '1',
    ) {}

    /**
     * @return array<string, string>
     */
    public function toArray(): array
    {
        return [
            'deductible_vat_percent' => $this->deductibleVatPercent,
            'non_deductible_vat_amount' => $this->nonDeductibleVatAmount,
            'deductible_cost_percent' => $this->deductibleCostPercent,
            'deductible_cost_amount' => $this->deductibleCostAmount,
            'cap_ratio' => $this->capRatio,
        ];
    }
}
