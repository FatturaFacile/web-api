<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Commands;

use Modules\MasterProductionSchedule\Domain\Enums\ForecastSource;

/**
 * Imports the statistical forecast (Mod 094) or the sales quotas (Mod 035) and the confirmed customer orders (Mod 037) into the
 * buckets of a horizon, optionally refreshes the on-hand stock and recalculates the plan.
 */
final readonly class ImportDemandForecastIntoMpsCommand
{
    public function __construct(
        public string $tenantId,
        public string $horizonId,
        public ForecastSource $source = ForecastSource::Auto,
        public bool $syncOnHand = true,
        public bool $recalculate = true,
    ) {}
}
