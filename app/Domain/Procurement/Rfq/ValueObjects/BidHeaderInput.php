<?php

declare(strict_types=1);

namespace App\Domain\Procurement\Rfq\ValueObjects;

/**
 * Input bid header data passed into BidScoringDomainService.
 *
 * The TCO fields are optional: customs duty percent, insurance and other landed charges (bid currency),
 * the bid payment terms and the cost of capital used to price them against the reference payment term.
 */
final readonly class BidHeaderInput
{
    /**
     * @param  list<BidLineInput>  $lines
     */
    public function __construct(
        public string $bidId,
        public string $supplierId,
        public string $currencyCode,
        public string $exchangeRateToRfq,
        public string $shippingCost,
        public float $supplierRatingScore,
        public array $lines,
        public string $customsDutyPercent = '0',
        public string $insuranceCost = '0',
        public string $otherLandedCharges = '0',
        public int $paymentTermsDays = 0,
        public string $costOfCapitalAnnualPercent = '0',
        public int $referencePaymentTermsDays = 0,
    ) {}
}
