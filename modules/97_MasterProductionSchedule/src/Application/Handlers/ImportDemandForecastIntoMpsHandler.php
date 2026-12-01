<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Handlers;

use Modules\MasterProductionSchedule\Application\Commands\ImportDemandForecastIntoMpsCommand;
use Modules\MasterProductionSchedule\Application\Services\MpsDemandImporter;
use Modules\MasterProductionSchedule\Application\Services\MpsLookup;
use Modules\MasterProductionSchedule\Application\Services\MpsRecalculator;

/**
 * Imports forecast (or quotas) and firm orders into the horizon and, unless told otherwise, recalculates the plan.
 */
final class ImportDemandForecastIntoMpsHandler
{
    public function __construct(
        private readonly MpsLookup $lookup,
        private readonly MpsDemandImporter $importer,
        private readonly MpsRecalculator $recalculator,
    ) {}

    /**
     * @return array{import: array<string, int>, recalculation: array<string, int>|null}
     */
    public function handle(ImportDemandForecastIntoMpsCommand $command): array
    {
        $horizon = $this->lookup->horizon($command->tenantId, $command->horizonId);
        $import = $this->importer->import($horizon, $command->source, $command->syncOnHand);

        return ['import' => $import, 'recalculation' => $command->recalculate ? $this->recalculator->recalculate($horizon) : null];
    }
}
