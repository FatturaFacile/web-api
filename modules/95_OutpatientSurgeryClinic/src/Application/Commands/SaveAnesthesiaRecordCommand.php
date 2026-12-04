<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Save the digital anaesthesia chart of the procedure.
 */
final readonly class SaveAnesthesiaRecordCommand
{
    /**
     * @param  array<string, mixed>  $record
     */
    public function __construct(
        public string $procedureId,
        public array $record,
    ) {}
}
