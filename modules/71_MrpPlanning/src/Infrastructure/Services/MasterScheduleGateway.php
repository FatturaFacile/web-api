<?php

declare(strict_types=1);

namespace Modules\MrpPlanning\Infrastructure\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\MrpPlanning\Domain\Contracts\MasterScheduleGatewayInterface;
use Modules\MrpPlanning\Domain\Enums\DemandSourceType;
use Modules\MrpPlanning\Domain\ValueObjects\DemandLine;

/**
 * Reads the master production schedule of Mod 062 from `mps_lines` (id, tenant_id, mfg_item_id, due_date, quantity): the
 * receipts the planner confirmed and released to MRP (module `97_MasterProductionSchedule`). Deleted lines and lines
 * without quantity are ignored; while the table does not exist the schedule is empty and a run plans on sales orders and
 * safety stock alone.
 */
final class MasterScheduleGateway implements MasterScheduleGatewayInterface
{
    public function demandBetween(string $tenantId, CarbonImmutable $from, CarbonImmutable $to): array
    {
        if (! Schema::hasTable('mps_lines')) {
            return [];
        }

        $rows = DB::table('mps_lines')->where('tenant_id', $tenantId)->whereNull('deleted_at')->where('quantity', '>', 0)
            ->whereDate('due_date', '>=', $from->toDateString())->whereDate('due_date', '<=', $to->toDateString())
            ->get(['id', 'mfg_item_id', 'due_date', 'quantity']);

        return $rows->map(static fn (object $row): DemandLine => new DemandLine(
            DemandSourceType::MpsLine, (string) $row->id, (string) $row->mfg_item_id, CarbonImmutable::parse((string) $row->due_date), (string) $row->quantity,
        ))->all();
    }
}
