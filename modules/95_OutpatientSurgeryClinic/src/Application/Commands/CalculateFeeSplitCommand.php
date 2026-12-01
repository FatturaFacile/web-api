<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Calculate the fee split of the surgical team of a procedure.
 */
final readonly class CalculateFeeSplitCommand
{
    public function __construct(
        public string $procedureId,
    ) {}
}
