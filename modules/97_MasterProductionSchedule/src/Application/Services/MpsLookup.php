<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Services;

use Modules\MasterProductionSchedule\Domain\Exceptions\MpsNotFoundException;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsItemSchedule;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsPlanningHorizon;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsTimeBucket;

/**
 * Tenant-scoped lookups that answer "not found" the same way for a missing and a foreign record.
 */
final class MpsLookup
{
    public function horizon(string $tenantId, string $id): MpsPlanningHorizon
    {
        return MpsPlanningHorizon::query()->where('tenant_id', $tenantId)->find($id)
            ?? throw new MpsNotFoundException('The planning horizon was not found.');
    }

    public function schedule(string $tenantId, string $id): MpsItemSchedule
    {
        return MpsItemSchedule::query()->where('tenant_id', $tenantId)->find($id)
            ?? throw new MpsNotFoundException('The item schedule was not found.');
    }

    public function bucket(string $tenantId, string $id): MpsTimeBucket
    {
        return MpsTimeBucket::query()->where('tenant_id', $tenantId)->find($id)
            ?? throw new MpsNotFoundException('The time bucket was not found.');
    }
}
