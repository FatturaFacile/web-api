<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;

/**
 * Adapter of one operational data source (ledger, payroll, assets, sales, hospitality, recruiting). A source whose tables are not installed
 * yields zero with an "unavailable" lineage instead of failing the compilation.
 */
interface SourceExtractor
{
    public function domain(): SourceDomain;

    public function extract(ExtractionSpec $spec): ExtractionResult;

    public function drilldown(ExtractionSpec $spec, int $page, int $perPage): DrilldownPage;
}
