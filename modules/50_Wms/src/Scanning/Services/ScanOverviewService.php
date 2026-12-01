<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Services;

use Modules\Wms\Scanning\Enums\SyncStatus;
use Modules\Wms\Scanning\Models\WmsScanEvent;
use Modules\Wms\Scanning\Models\WmsScannerDevice;
use Modules\Wms\Scanning\Models\WmsScanSyncLog;

/**
 * The figures of the supervisor console for the last 24 hours: scans by signal and flow, error rate, latency, devices online and
 * the sync conflicts still open.
 */
final class ScanOverviewService
{
    /**
     * @return array<string, mixed>
     */
    public function overview(string $tenantId, ?string $warehouseId): array
    {
        $events = WmsScanEvent::query()
            ->where('tenant_id', $tenantId)
            ->where('scanned_at', '>=', now()->subDay())
            ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId));
        $bySignal = (clone $events)->selectRaw('signal, COUNT(*) AS total')->groupBy('signal')->pluck('total', 'signal');
        $byWorkflow = (clone $events)->selectRaw('workflow, COUNT(*) AS total')->groupBy('workflow')->pluck('total', 'workflow');
        $total = (int) $bySignal->sum();
        $errors = (int) ($bySignal['error'] ?? 0);

        $devices = WmsScannerDevice::query()
            ->where('tenant_id', $tenantId)
            ->where('status', WmsScannerDevice::STATUS_ACTIVE)
            ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))
            ->get();
        $staleAfter = (int) config('wms_scanning.heartbeat_stale_minutes', 5);

        return [
            'window_hours' => 24,
            'scans' => $total,
            'success' => (int) ($bySignal['success'] ?? 0),
            'warnings' => (int) ($bySignal['warning'] ?? 0),
            'errors' => $errors,
            'error_rate' => $total > 0 ? round($errors / $total * 100, 1) : 0.0,
            'average_latency_ms' => (int) round((float) (clone $events)->whereNotNull('latency_ms')->avg('latency_ms')),
            'by_workflow' => $byWorkflow,
            'devices_total' => $devices->count(),
            'devices_online' => $devices->filter(static fn (WmsScannerDevice $device): bool => $device->isOnline($staleAfter))->count(),
            'open_conflicts' => WmsScanSyncLog::query()->where('tenant_id', $tenantId)->where('status', SyncStatus::Conflict->value)->count(),
        ];
    }
}
