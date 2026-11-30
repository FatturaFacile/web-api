<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Split the billed amount of the episode between the payers and the patient.
 */
final readonly class SplitBillingCommand
{
    /**
     * @param  list<array<string, mixed>>  $payers
     */
    public function __construct(
        public string $procedureId,
        public array $payers,
        public bool $persist,
    ) {}
}
