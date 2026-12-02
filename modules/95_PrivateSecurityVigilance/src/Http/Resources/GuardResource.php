<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrivateSecurityVigilance\Application\Services\ComplianceService;
use Modules\PrivateSecurityVigilance\Models\SecurityGuard;

/**
 * @mixin SecurityGuard
 */
final class GuardResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'user_id' => $this->user_id,
            'employee_id' => $this->employee_id,
            'badge_number' => $this->badge_number,
            'full_name' => $this->full_name,
            'qualification' => $this->qualification->value,
            'jurisdiction_profile' => $this->jurisdiction_profile->value,
            'weapon_serial' => $this->weapon_serial,
            'weapon_caliber' => $this->weapon_caliber,
            'radio_terminal_id' => $this->radio_terminal_id,
            'availability_status' => $this->availability_status->value,
            'is_active' => $this->is_active,
            'compliance_level' => app(ComplianceService::class)->level($this->resource)->value,
            'licenses' => LicenseResource::collection($this->whenLoaded('licenses')),
        ];
    }
}
