<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Record the gauze and instrument counts (initial or final) and reconcile them.
 */
final readonly class RecordCountsCommand
{
    public function __construct(
        public string $procedureId,
        public string $stage,
        public int $gauze,
        public int $instruments,
    ) {}
}
