<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services\Extraction;

use Carbon\CarbonImmutable;

/**
 * A decoupled adapter that reads the activity data of one ERP area (fleet, facility meters, travel, shipments, purchases,
 * HR) and turns it into emission candidates. An adapter whose source tables are not installed yields nothing, so the
 * cockpit works with whichever modules a company runs.
 */
interface EmissionSourceExtractor
{
    /**
     * Stable key of the source, reported in the calculation summary.
     */
    public function key(): string;

    /**
     * @param  string  $region  default region of the company (IT, CH or EU), used to pick the emission factor
     */
    public function extract(string $tenantId, CarbonImmutable $from, CarbonImmutable $to, string $region): ExtractionResult;
}
