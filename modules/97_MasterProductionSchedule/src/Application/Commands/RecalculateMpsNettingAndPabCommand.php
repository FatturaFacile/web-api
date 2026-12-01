<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Commands;

/**
 * Recalculates the working days, the time fence zones, the forecast netting, the suggested receipts, the PAB, the ATP and the
 * RCCP load of a horizon. Frozen buckets keep their confirmed receipts.
 */
final readonly class RecalculateMpsNettingAndPabCommand
{
    public function __construct(public string $tenantId, public string $horizonId) {}
}
