<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AttendanceTracking\Models\VirtualGeofenceSite;

/**
 * The kiosk secret never leaves the API: the resource only says whether a terminal secret is active and when it was issued. The secret itself is
 * returned once, by the issue endpoint (the "kiosk_token" field the controller adds).
 *
 * @mixin VirtualGeofenceSite
 */
final class GeofenceSiteResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'name' => $this->name,
            'code' => $this->code,
            'address' => $this->address,
            'country_code' => $this->country_code,
            'latitude' => (float) $this->latitude,
            'longitude' => (float) $this->longitude,
            'radius_meters' => $this->radius_meters,
            'allowed_wifi_ssids' => $this->allowed_wifi_ssids ?? [],
            'has_kiosk_token' => $this->hasKioskToken(),
            'kiosk_token_issued_at' => $this->kiosk_token_issued_at?->toIso8601String(),
            'is_active' => $this->is_active,
        ];
    }
}
