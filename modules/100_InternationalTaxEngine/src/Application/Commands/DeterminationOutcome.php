<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxDeterminationInput;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxTreatment;
use Modules\InternationalTaxEngine\Domain\ValueObjects\ThresholdState;

/**
 * Result of a determination: the resolved treatment, the thresholds it was decided under and the API payload.
 */
final readonly class DeterminationOutcome
{
    /**
     * @param  array<string, mixed>  $payload
     */
    public function __construct(
        public TaxDeterminationInput $input,
        public TaxTreatment $treatment,
        public ThresholdState $state,
        public string $strategy,
        public array $payload,
    ) {}
}
