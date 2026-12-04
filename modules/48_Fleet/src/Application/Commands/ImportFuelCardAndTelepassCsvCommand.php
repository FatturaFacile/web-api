<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Commands;

/**
 * Imports a fuel card (Q8, Eni, IP, DKV, UTA) or Telepass CSV into the expense log; a dry run only checks the file.
 */
final readonly class ImportFuelCardAndTelepassCsvCommand
{
    /**
     * @param  array<string, string|int>  $columnMapping  Canonical field => header name or column position.
     */
    public function __construct(
        public string $tenantId,
        public string $content,
        public ?string $filename,
        public string $provider = 'auto',
        public array $columnMapping = [],
        public bool $dryRun = false,
        public ?string $defaultVatRate = null,
        public ?string $actorId = null,
    ) {}
}
