<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Handlers;

use Modules\MasterProductionSchedule\Application\Queries\GetMpsReleaseValidationQuery;
use Modules\MasterProductionSchedule\Application\Services\MpsLookup;
use Modules\MasterProductionSchedule\Application\Services\MpsReleaseValidator;

/**
 * The pre-release validation summary shown before "Freeze and release to MRP".
 */
final class GetMpsReleaseValidationHandler
{
    public function __construct(private readonly MpsLookup $lookup, private readonly MpsReleaseValidator $validator) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetMpsReleaseValidationQuery $query): array
    {
        return $this->validator->validate($this->lookup->horizon($query->tenantId, $query->horizonId), $query->scheduleIds);
    }
}
