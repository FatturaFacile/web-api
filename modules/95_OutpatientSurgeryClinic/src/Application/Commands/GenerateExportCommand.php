<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Generate a regulatory flow of the episode (MediData, Sistema TS, SDO / ASA).
 */
final readonly class GenerateExportCommand
{
    /**
     * @param  array<string, mixed>  $options
     */
    public function __construct(
        public string $procedureId,
        public string $flow,
        public array $options,
    ) {}
}
