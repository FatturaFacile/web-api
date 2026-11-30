<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Move a scheduled procedure (and optionally change its team, room or kit).
 */
final readonly class RescheduleProcedureCommand
{
    /**
     * @param  array<string, mixed>  $data
     */
    public function __construct(
        public string $procedureId,
        public array $data,
    ) {}
}
