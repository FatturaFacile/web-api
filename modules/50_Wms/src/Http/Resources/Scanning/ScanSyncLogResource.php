<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Scanning;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Scanning\Models\WmsScanSyncLog;

/**
 * An event of a terminal's offline queue with its outcome; a conflict carries its code and reason.
 *
 * @mixin WmsScanSyncLog
 */
final class ScanSyncLogResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'device_id' => $this->device_id,
            'device_uid' => $this->device_uid,
            'user_id' => $this->user_id,
            'client_event_uuid' => $this->client_event_uuid,
            'sequence_number' => $this->sequence_number,
            'workflow' => $this->workflow,
            'operation' => $this->operation,
            'payload' => $this->payload,
            'result' => $this->result,
            'status' => $this->status,
            'conflict_code' => $this->conflict_code,
            'conflict_message' => $this->conflict_message,
            'scanned_at' => $this->scanned_at->toIso8601String(),
            'processed_at' => $this->processed_at?->toIso8601String(),
            'resolved_by' => $this->resolved_by,
            'resolved_at' => $this->resolved_at?->toIso8601String(),
            'resolution' => $this->resolution,
            'resolution_note' => $this->resolution_note,
            'auto_resolution_policy' => $this->auto_resolution_policy,
        ];
    }
}
