<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\ValueObjects;

use Carbon\CarbonImmutable;
use Modules\InternationalTaxEngine\Domain\Enums\AllocationMethod;
use Modules\InternationalTaxEngine\Domain\Enums\BuyerType;
use Modules\InternationalTaxEngine\Domain\Enums\ProductTaxGroup;

/**
 * Facts of one document line the decision matrix works on. The tax point is the service period (Art. 115 MWSTG: the supply, not the invoice date);
 * without a period the supply is a single day, the invoice date.
 */
final readonly class TaxDeterminationInput
{
    public function __construct(
        public string $sellerCountry,
        public string $shipFromCountry,
        public string $shipToCountry,
        public BuyerType $buyerType,
        public ProductTaxGroup $productGroup,
        public string $netAmount,
        public string $currency,
        public CarbonImmutable $invoiceDate,
        public ?CarbonImmutable $serviceStart = null,
        public ?CarbonImmutable $serviceEnd = null,
        public ?bool $buyerViesValid = null,
        public ?string $buyerVatNumber = null,
        public string $locale = 'en',
        public ?string $documentLocale = null,
        public ?bool $ossThresholdExceeded = null,
        public ?bool $mailOrderThresholdExceeded = null,
        public ?string $consignmentValueEur = null,
        public ?string $consignmentTaxChf = null,
        public AllocationMethod $allocationMethod = AllocationMethod::DayCount,
    ) {}

    public function periodStart(): CarbonImmutable
    {
        return ($this->serviceStart ?? $this->invoiceDate)->startOfDay();
    }

    public function periodEnd(): CarbonImmutable
    {
        $end = ($this->serviceEnd ?? $this->serviceStart ?? $this->invoiceDate)->startOfDay();

        return $end->lessThan($this->periodStart()) ? $this->periodStart() : $end;
    }

    /**
     * The date the rate of a fixed code is read at: the start of the supply.
     */
    public function supplyDate(): CarbonImmutable
    {
        return $this->periodStart();
    }

    public function isBusinessBuyer(): bool
    {
        return $this->buyerType === BuyerType::B2bValidViesOrUid;
    }

    public function hasValidVies(): bool
    {
        return $this->isBusinessBuyer() && $this->buyerViesValid === true;
    }
}
