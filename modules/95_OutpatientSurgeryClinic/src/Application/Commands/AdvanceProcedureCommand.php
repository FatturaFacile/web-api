<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Move a procedure to the next gated state: check-in, skin incision or closure.
 */
final readonly class AdvanceProcedureCommand
{
    public function __construct(
        public string $procedureId,
        public string $target,
    ) {}
}
