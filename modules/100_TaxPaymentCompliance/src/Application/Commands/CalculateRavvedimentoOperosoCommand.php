<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Commands;

/** Calculates and stores a ravvedimento operoso; with an F24 id the tax, penalty and interest rows are appended to it. */
final readonly class CalculateRavvedimentoOperosoCommand
{
    public function __construct(
        public array $input,
        public ?string $userId = null,
        public ?string $f24Id = null,
    ) {}
}
