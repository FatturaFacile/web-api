<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Handlers;

use Modules\Fleet\Application\Commands\ImportFuelCardAndTelepassCsvCommand;
use Modules\Fleet\Services\Import\FuelCardImportService;

/**
 * Runs the import of a fuel card or Telepass file.
 */
final readonly class ImportFuelCardAndTelepassCsvHandler
{
    public function __construct(private FuelCardImportService $importer) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(ImportFuelCardAndTelepassCsvCommand $command): array
    {
        return $this->importer->import($command->tenantId, $command->content, $command->filename, $command->provider, $command->columnMapping, $command->dryRun, $command->defaultVatRate, $command->actorId);
    }
}
