<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Queries;

/** Real time actuarial breakdown of a ravvedimento operoso. */
final readonly class SimulateRavvedimentoOperosoQuery
{
    public function __construct(
        public array $input,
    ) {}
}
