<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\ValueObjects;

use Carbon\CarbonImmutable;

/** An annual interest rate (percent) in force from `from` to `to` inclusive (to null = still in force). */
final readonly class InterestRatePeriod
{
    public function __construct(
        public CarbonImmutable $from,
        public ?CarbonImmutable $to,
        public float $annualPercent,
    ) {}

    public function covers(CarbonImmutable $day): bool
    {
        return $day->greaterThanOrEqualTo($this->from) && ($this->to === null || $day->lessThanOrEqualTo($this->to));
    }
}
