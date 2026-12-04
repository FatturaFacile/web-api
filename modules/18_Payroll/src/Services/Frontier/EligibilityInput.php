<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

/**
 * The facts the classification of a frontier worker rests on. Dates are Y-m-d strings.
 */
final readonly class EligibilityInput
{
    public function __construct(
        public ?string $residenceCountry,
        public ?string $workCanton,
        public ?string $permitType,
        public ?bool $returnsDaily,
        public int $nightsAway = 0,
        public ?bool $municipalityInZone = null,
        public ?string $statusValidFrom = null,
        public ?string $continuousSince = null,
        public bool $employmentInterrupted = false,
        public ?FrontierRegime $storedRegime = null,
        public ?string $tariffLetter = null,
    ) {}
}
