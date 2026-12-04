<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Wms\Models\PickingTask;
use Modules\Wms\Models\PickingTaskLine;
use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Models\WmsVlmRequest;
use Modules\Wms\Vlm\Enums\VlmRequestStatus;
use Modules\Wms\Vlm\Enums\VlmRequestType;

/**
 * Sends the stops of a pick task that sit in a zone served by a vertical lift to that lift, one tray request per stop. The tray is
 * the bin of the stop (its code is the tray code the gateway knows). A stop that already has an open or completed request is not
 * sent again, so starting a task twice, or dispatching it by hand after it started, is harmless.
 */
final class VlmPickDispatcher
{
    public function __construct(
        private readonly VlmRequestService $requests,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return list<WmsVlmRequest> The requests made now.
     */
    public function dispatchTask(PickingTask $task, ?string $userId = null): array
    {
        $tenantId = (string) ($task->tenant_id ?? $this->tenantContext->getTenantId());
        $lines = PickingTaskLine::query()
            ->where('picking_task_id', $task->id)
            ->whereIn('status', ['pending', 'skipped'])
            ->whereNotNull('source_location_id')
            ->orderBy('route_sequence')
            ->get();

        if ($lines->isEmpty()) {
            return [];
        }

        $zones = $this->zonesOfBins($tenantId, $lines->pluck('source_location_id')->unique()->values()->all());
        $devices = WmsVlmDevice::query()
            ->where('warehouse_id', $task->warehouse_id)
            ->where('is_active', true)
            ->whereNotNull('warehouse_zone_id')
            ->whereIn('warehouse_zone_id', array_values(array_unique($zones)))
            ->get()
            ->keyBy('warehouse_zone_id');

        if ($devices->isEmpty()) {
            return [];
        }

        $handled = WmsVlmRequest::query()
            ->whereIn('picking_task_line_id', $lines->pluck('id')->all())
            ->whereIn('status', [...VlmRequestStatus::open(), VlmRequestStatus::Completed->value])
            ->pluck('picking_task_line_id')
            ->all();
        $codes = WarehouseBin::query()->whereIn('id', array_keys($zones))->pluck('code', 'id');
        $made = [];

        foreach ($lines as $line) {
            $device = $devices->get($zones[(string) $line->source_location_id] ?? '');

            if ($device === null || in_array($line->id, $handled, true)) {
                continue;
            }

            $made[] = $this->requests->submit($device, [
                'request_type' => VlmRequestType::Pick->value,
                'tray_code' => (string) $codes->get($line->source_location_id, $line->source_location_id),
                'stock_item_id' => $line->stock_item_id,
                'lot_id' => $line->lot_id,
                'quantity' => $line->quantity_requested,
                'picking_task_id' => $task->id,
                'picking_task_line_id' => $line->id,
            ], $userId);
        }

        return $made;
    }

    /**
     * The warehouse zone of each bin (bin, rack, aisle, zone).
     *
     * @param  list<string>  $binIds
     * @return array<string, string> bin id => zone id
     */
    private function zonesOfBins(string $tenantId, array $binIds): array
    {
        return DB::table('warehouse_bins as b')
            ->join('warehouse_racks as r', 'r.id', '=', 'b.warehouse_rack_id')
            ->join('warehouse_aisles as a', 'a.id', '=', 'r.warehouse_aisle_id')
            ->where('b.tenant_id', $tenantId)
            ->whereIn('b.id', $binIds)
            ->pluck('a.warehouse_zone_id', 'b.id')
            ->map(static fn (mixed $zone): string => (string) $zone)
            ->all();
    }
}
