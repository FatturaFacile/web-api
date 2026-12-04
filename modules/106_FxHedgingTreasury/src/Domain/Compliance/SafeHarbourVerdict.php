<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Compliance;

use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourStatus;

/**
 * Outcome of the safe harbour validation of a rate. The delta is the applied rate against the limit in percentage points (negative: outside the
 * safe harbour). A breach risks the requalification of the gap as a hidden profit distribution (geldwerte Leistung) subject to the Swiss withholding
 * tax: the gap interest is the base, the tax is shown on the base and grossed up (when the company bears the tax: base x rate / (100 - rate)).
 */
final readonly class SafeHarbourVerdict
{
    public function __construct(
        public SafeHarbourStatus $status,
        public string $appliedRate,
        public ?string $referenceRate,
        public ?string $delta,
        public string $hiddenDistributionBase,
        public string $withholdingTaxRate,
        public string $withholdingTaxAmount,
        public string $withholdingTaxGrossedUp,
        public string $messageCode,
        public ?string $circularReference,
    ) {}

    /**
     * @return array<string, string|null>
     */
    public function toArray(): array
    {
        return [
            'status' => $this->status->value,
            'applied_rate' => $this->appliedRate,
            'reference_rate' => $this->referenceRate,
            'delta' => $this->delta,
            'hidden_distribution_base' => $this->hiddenDistributionBase,
            'withholding_tax_rate' => $this->withholdingTaxRate,
            'withholding_tax_amount' => $this->withholdingTaxAmount,
            'withholding_tax_grossed_up' => $this->withholdingTaxGrossedUp,
            'message_code' => $this->messageCode,
            'circular_reference' => $this->circularReference,
        ];
    }
}
