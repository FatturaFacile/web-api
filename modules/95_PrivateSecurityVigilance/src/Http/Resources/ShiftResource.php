<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrivateSecurityVigilance\Models\GuardShiftSchedule;

/**
 * @mixin GuardShiftSchedule
 */
final class ShiftResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'customer_id' => $this->customer_id,
            'site_id' => $this->site_id,
            'security_guard_id' => $this->security_guard_id,
            'vehicle_code' => $this->vehicle_code,
            'patrol_tour_id' => $this->patrol_tour_id,
            'service_type' => $this->service_type->value,
            'scheduled_start_at' => $this->scheduled_start_at->toIso8601String(),
            'scheduled_end_at' => $this->scheduled_end_at->toIso8601String(),
            'actual_start_at' => $this->actual_start_at?->toIso8601String(),
            'actual_end_at' => $this->actual_end_at?->toIso8601String(),
            'requires_armed_guard' => $this->requires_armed_guard,
            'shift_status' => $this->shift_status->value,
            'man_down_alert_active' => $this->man_down_alert_active,
            'man_down_triggered_at' => $this->man_down_triggered_at?->toIso8601String(),
            'man_down_acknowledged_by' => $this->man_down_acknowledged_by,
            'man_down_acknowledged_at' => $this->man_down_acknowledged_at?->toIso8601String(),
            'handover_notes' => $this->handover_notes,
            'guard' => $this->whenLoaded('securityGuard', fn (): array => ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number, 'qualification' => $this->securityGuard->qualification->value]),
            'site' => $this->whenLoaded('site', fn (): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code]),
            'tour' => $this->whenLoaded('tour', fn (): ?array => $this->tour === null ? null : ['id' => (string) $this->tour->id, 'tour_code' => $this->tour->tour_code, 'name' => $this->tour->name]),
        ];
    }
}
