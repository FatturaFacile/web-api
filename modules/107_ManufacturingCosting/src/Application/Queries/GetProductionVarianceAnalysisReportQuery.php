<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Commands;

use Modules\ManufacturingCosting\Domain\Enums\ValuationStandard;

/**
 * Filters of the production variance analysis: period, department, work center, item, variance category and the statutory standard of the WIP schedule.
 */
final readonly class GetProductionVarianceAnalysisReportQuery
{
    public function __construct(
        public ?string $from = null,
        public ?string $to = null,
        public ?string $departmentCode = null,
        public ?string $workCenterId = null,
        public ?string $itemId = null,
        public ?string $category = null,
        public ValuationStandard $standard = ValuationStandard::ItalianOic13Tuir,
        public ?int $fiscalYear = null,
    ) {}
}
