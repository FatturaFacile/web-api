<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrivateSecurityVigilance\Models\NfcCheckpointScan;

/**
 * @mixin NfcCheckpointScan
 */
final class ScanResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'patrol_tour_id' => $this->patrol_tour_id,
            'guard_shift_schedule_id' => $this->guard_shift_schedule_id,
            'patrol_tour_checkpoint_id' => $this->patrol_tour_checkpoint_id,
            'security_guard_id' => $this->security_guard_id,
            'client_reference' => $this->client_reference,
            'scanned_nfc_uid' => $this->scanned_nfc_uid,
            'scanned_at' => $this->scanned_at?->toIso8601String(),
            'synced_at' => $this->synced_at?->toIso8601String(),
            'latitude' => $this->latitude === null ? null : (float) $this->latitude,
            'longitude' => $this->longitude === null ? null : (float) $this->longitude,
            'gps_distance_meters' => $this->gps_distance_meters === null ? null : (float) $this->gps_distance_meters,
            'sequence_valid' => $this->sequence_valid,
            'within_time_window' => $this->within_time_window,
            'scan_status' => $this->scan_status->value,
            'anomaly_notes' => $this->anomaly_notes,
            'photo_evidence_path' => $this->photo_evidence_path,
            'checkpoint' => $this->whenLoaded('checkpoint', fn (): ?array => $this->checkpoint === null ? null : ['id' => (string) $this->checkpoint->id, 'checkpoint_name' => $this->checkpoint->checkpoint_name, 'sequence_order' => $this->checkpoint->sequence_order]),
            'guard' => $this->whenLoaded('securityGuard', fn (): ?array => $this->securityGuard === null ? null : ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name]),
        ];
    }
}
