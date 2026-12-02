<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Record a drug administration (narcotics go into the register with a witness).
 */
final readonly class AdministerDrugCommand
{
    /**
     * @param  array<string, mixed>  $data
     */
    public function __construct(
        public string $procedureId,
        public array $data,
    ) {}
}
