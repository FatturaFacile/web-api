<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Queries;

/**
 * The MPS matrix of a horizon: the bucket columns with their time fence zones and working days, one block of rows per item schedule, and the RCCP load series.
 */
final readonly class GetMpsMatrixGridQuery
{
    public function __construct(public string $tenantId, public string $horizonId, public ?string $warehouseId = null, public ?string $search = null) {}
}
