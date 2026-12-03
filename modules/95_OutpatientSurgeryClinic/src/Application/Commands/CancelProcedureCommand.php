<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Cancel a procedure that has not reached the incision.
 */
final readonly class CancelProcedureCommand
{
    public function __construct(
        public string $procedureId,
        public ?string $reason,
    ) {}
}
