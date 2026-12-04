<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Scanning;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Scanning\Models\WmsScanEvent;

/**
 * One line of the scan activity log: the raw code, what it decoded to and the feedback that went back.
 *
 * @mixin WmsScanEvent
 */
final class ScanEventResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'device_id' => $this->device_id,
            'device_name' => $this->whenLoaded('device', fn (): ?string => $this->device?->name),
            'warehouse_id' => $this->warehouse_id,
            'user_id' => $this->user_id,
            'workflow' => $this->workflow,
            'step' => $this->step,
            'operation' => $this->operation,
            'raw_scan' => $this->raw_scan,
            'symbology' => $this->symbology,
            'scan_kind' => $this->scan_kind,
            'resolved_type' => $this->resolved_type,
            'parsed' => $this->parsed ?? (object) [],
            'signal' => $this->signal,
            'error_code' => $this->error_code,
            'message' => $this->message,
            'latency_ms' => $this->latency_ms,
            'client_event_uuid' => $this->client_event_uuid,
            'scanned_at' => $this->scanned_at->toIso8601String(),
        ];
    }
}
