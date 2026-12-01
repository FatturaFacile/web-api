<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Services;

use Carbon\CarbonImmutable;
use Modules\Wms\Scanning\Gs1\DecodedScan;
use Modules\Wms\Scanning\Models\WmsScanEvent;
use Modules\Wms\Scanning\Models\WmsScannerDevice;
use Modules\Wms\Scanning\Support\ScanFeedback;

/**
 * Writes the log of scans the supervisor console reads. A scan is logged with what it decoded to and the feedback that went
 * back; the log never stops a scan: a failure to write it is not the operator's problem.
 */
final class ScanEventRecorder
{
    /**
     * @param  array{workflow: string, operation: string, step?: ?string, device_uid?: ?string, warehouse_id?: ?string, client_event_uuid?: ?string, scanned_at?: ?string, started_at?: ?float}  $context
     * @param  array<string, mixed>|null  $resolution
     */
    public function record(string $tenantId, ?string $userId, array $context, string $raw, ?DecodedScan $decoded, ?array $resolution, ScanFeedback $feedback): ?WmsScanEvent
    {
        try {
            $device = isset($context['device_uid']) ? WmsScannerDevice::query()->where('tenant_id', $tenantId)->where('device_uid', $context['device_uid'])->first() : null;
            $latency = isset($context['started_at']) ? (int) round((microtime(true) - $context['started_at']) * 1000) : null;

            return WmsScanEvent::query()->create([
                'tenant_id' => $tenantId,
                'device_id' => $device?->id,
                'warehouse_id' => $context['warehouse_id'] ?? $device?->warehouse_id,
                'user_id' => $userId,
                'workflow' => $context['workflow'],
                'step' => $context['step'] ?? null,
                'operation' => $context['operation'],
                'raw_scan' => mb_substr($raw, 0, 1000),
                'symbology' => $decoded?->symbology,
                'scan_kind' => $decoded?->kind,
                'resolved_type' => $resolution['entity_type'] ?? null,
                'parsed' => $decoded !== null ? ['attributes' => $decoded->attributes, 'errors' => $decoded->errors, 'warnings' => $decoded->warnings] : null,
                'signal' => $feedback->signal->value,
                'error_code' => $feedback->isError() || $feedback->signal->value === 'warning' ? $feedback->code : null,
                'message' => $feedback->message,
                'latency_ms' => $latency,
                'client_event_uuid' => $context['client_event_uuid'] ?? null,
                'scanned_at' => isset($context['scanned_at']) ? CarbonImmutable::parse($context['scanned_at']) : now(),
            ]);
        } catch (\Throwable $error) {
            report($error);

            return null;
        }
    }
}
