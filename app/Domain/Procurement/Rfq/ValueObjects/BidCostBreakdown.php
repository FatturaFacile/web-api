<?php

declare(strict_types=1);

namespace App\Domain\Procurement\Rfq\ValueObjects;

/**
 * Cost build-up of a supplier bid, expressed in the bid currency (4 decimals).
 *
 * landedCost = net + shipping + insurance + customs duty + other landed charges.
 * totalCostOfOwnership = landedCost + financingCost (financing may be negative when the supplier
 * grants longer payment terms than the reference term).
 */
final readonly class BidCostBreakdown
{
    public function __construct(
        public string $netAmount,
        public string $shippingCost,
        public string $insuranceCost,
        public string $customsDuty,
        public string $otherLandedCharges,
        public string $landedCost,
        public string $financingCost,
        public string $totalCostOfOwnership,
    ) {}

    /**
     * @return array{net_amount: string, shipping_cost: string, insurance_cost: string, customs_duty: string, other_landed_charges: string, landed_cost: string, financing_cost: string, total_cost_of_ownership: string}
     */
    public function toArray(): array
    {
        return [
            'net_amount' => $this->netAmount,
            'shipping_cost' => $this->shippingCost,
            'insurance_cost' => $this->insuranceCost,
            'customs_duty' => $this->customsDuty,
            'other_landed_charges' => $this->otherLandedCharges,
            'landed_cost' => $this->landedCost,
            'financing_cost' => $this->financingCost,
            'total_cost_of_ownership' => $this->totalCostOfOwnership,
        ];
    }
}
