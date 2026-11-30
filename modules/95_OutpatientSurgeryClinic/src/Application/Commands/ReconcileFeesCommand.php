<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Bring the collected amount of the accrued fees in line with the invoice payments.
 */
final readonly class ReconcileFeesCommand
{
    public function __construct(
        public ?string $procedureId,
    ) {}
}
