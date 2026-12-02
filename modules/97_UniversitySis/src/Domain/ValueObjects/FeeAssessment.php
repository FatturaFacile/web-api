<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\ValueObjects;

/**
 * Result of a fee calculation: the amounts per component in cents (never floats), the flags that explain the amount and the CIU contribution that is billed
 * to a canton instead of the student.
 */
final readonly class FeeAssessment
{
    /**
     * @param  array<string, int>  $componentsCents  Amount in cents by fee component, only the components that are due.
     * @param  list<string>  $notes  Codes of the rules that applied (translated by the client, UNI.FEE_NOTE.<code>).
     */
    public function __construct(
        public array $componentsCents,
        public bool $noTaxAreaApplied = false,
        public bool $dsuExempt = false,
        public int $meritReductionCents = 0,
        public int $ciuContributionCents = 0,
        public ?string $ciuDebtorCanton = null,
        public array $notes = [],
    ) {}

    public function totalCents(): int
    {
        return (int) array_sum($this->componentsCents);
    }
}
