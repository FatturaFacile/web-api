<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\ValueObjects;

use Modules\TaxPaymentCompliance\Domain\Enums\RavvedimentoTier;

/** Outcome of a ravvedimento operoso calculation; every amount is in integer cents. */
final readonly class RavvedimentoResult
{
    /**
     * @param  list<InterestSegment>  $interestSegments
     */
    public function __construct(
        public int $delayDays,
        public RavvedimentoTier $tier,
        public string $tierRuleCode,
        public float $reducedPenaltyPercent,
        public int $penaltyCents,
        public array $interestSegments,
        public int $interestCents,
    ) {}

    public function totalCents(): int
    {
        return $this->penaltyCents + $this->interestCents;
    }
}
