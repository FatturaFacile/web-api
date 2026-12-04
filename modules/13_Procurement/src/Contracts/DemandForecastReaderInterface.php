<?php

declare(strict_types=1);

namespace Modules\Procurement\Contracts;

use Carbon\CarbonInterface;

/**
 * Read contract on the demand forecast of an item, so reorder triggers do not depend on the forecasting module.
 */
interface DemandForecastReaderInterface
{
    /**
     * Forecast demand of the stock item in the period, prorated on the days the forecast periods overlap; null when no
     * forecast covers the item (the caller falls back to the reorder rule alone).
     */
    public function demandBetween(string $tenantId, string $stockItemId, ?string $warehouseId, CarbonInterface $from, CarbonInterface $to): ?string;
}
