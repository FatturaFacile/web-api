<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrivateSecurityVigilance\Models\PatrolTourCheckpoint;

/**
 * @mixin PatrolTourCheckpoint
 */
final class CheckpointResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'patrol_tour_id' => $this->patrol_tour_id,
            'sequence_order' => (int) $this->sequence_order,
            'checkpoint_name' => $this->checkpoint_name,
            'nfc_tag_uid' => $this->nfc_tag_uid,
            'qr_fallback_code' => $this->qr_fallback_code,
            'latitude' => $this->latitude === null ? null : (float) $this->latitude,
            'longitude' => $this->longitude === null ? null : (float) $this->longitude,
            'geofence_radius_meters' => (int) $this->geofence_radius_meters,
            'expected_offset_minutes' => (int) $this->expected_offset_minutes,
            'mandatory_photo' => $this->mandatory_photo,
            'instructions' => $this->instructions,
        ];
    }
}
