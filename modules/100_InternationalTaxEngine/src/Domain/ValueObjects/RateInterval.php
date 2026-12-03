<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\ValueObjects;

use Carbon\CarbonImmutable;
use Modules\InternationalTaxEngine\Domain\Services\Money;

/**
 * A validity interval of the rate of a VAT code: inclusive dates, a null end means currently active.
 */
final readonly class RateInterval
{
    public function __construct(
        public string $id,
        public string $vatCode,
        public CarbonImmutable $validFrom,
        public ?CarbonImmutable $validTo,
        public string $percentageRate,
        public ?string $estvFormCode = null,
        public ?string $sdiNaturaCode = null,
    ) {}

    public function contains(CarbonImmutable $date): bool
    {
        $day = $date->startOfDay();

        return $day->greaterThanOrEqualTo($this->validFrom->startOfDay())
            && ($this->validTo === null || $day->lessThanOrEqualTo($this->validTo->startOfDay()));
    }

    public function rateMilli(): int
    {
        return Money::rateMilli($this->percentageRate);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'id' => $this->id,
            'vat_code' => $this->vatCode,
            'valid_from_date' => $this->validFrom->toDateString(),
            'valid_to_date' => $this->validTo?->toDateString(),
            'percentage_rate' => $this->percentageRate,
            'estv_form_code_ch' => $this->estvFormCode,
            'sdi_natura_code_it' => $this->sdiNaturaCode,
        ];
    }
}
