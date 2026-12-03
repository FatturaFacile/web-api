<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Commands;

use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;
use Modules\IndustrialCostAccounting\Domain\Enums\AllocationMethod;

/**
 * Runs the BAB allocation of a period: SIMULATE previews it (stored as a simulation), COMMIT closes the period and posts the analytical entries.
 */
final readonly class ExecuteStepDownCostCenterAllocationCommand
{
    public const string SIMULATE = 'SIMULATE';

    public const string COMMIT = 'COMMIT';

    /**
     * @param  array<string, array{actual_hours?: float|int|string|null, standard_hours_allowed?: float|int|string|null}>  $hours  by cost center id (overrides the ERP hours)
     */
    public function __construct(
        public int $year,
        public int $month,
        public AccountingStandard $standard,
        public AllocationMethod $method,
        public string $mode = self::SIMULATE,
        public bool $collectFromErp = true,
        public array $hours = [],
        public ?string $executedBy = null,
    ) {}
}
