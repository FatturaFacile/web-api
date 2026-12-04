<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Fleet\Models\FleetDeadline;
use Modules\Fleet\Services\DeadlineService;

/**
 * A compliance deadline with the days left to its expiry.
 *
 * @mixin FleetDeadline
 */
final class DeadlineResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $days = DeadlineService::daysToExpiry($this->resource);

        return [
            'id' => $this->id,
            'vehicle_id' => $this->vehicle_id,
            'vehicle' => $this->whenLoaded('vehicle', fn (): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate]),
            'deadline_type' => $this->deadline_type,
            'provider' => $this->provider,
            'reference' => $this->reference,
            'expires_on' => $this->expires_on->toDateString(),
            'days_to_expiry' => $days,
            'is_expired' => $this->status === FleetDeadline::Open && $days < 0,
            'cost' => $this->cost,
            'currency' => $this->currency,
            'status' => $this->status,
            'renewed_at' => $this->renewed_at?->toIso8601String(),
            'completed_at' => $this->completed_at?->toIso8601String(),
            'alert_stage' => $this->alert_stage,
            'last_alerted_at' => $this->last_alerted_at?->toIso8601String(),
            'compliance_status' => $this->complianceStatus(),
            'contract_mileage_limit_km' => $this->contract_mileage_limit_km,
            'notes' => $this->notes,
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }

    /**
     * The state of the deadline in the alert cycle: pending until the first alert (60 days), then the last alert sent (60, 30, 7 days or
     * overdue), or completed once it is renewed or closed.
     */
    private function complianceStatus(): string
    {
        if ($this->status !== FleetDeadline::Open) {
            return 'completed';
        }

        return match ($this->alert_stage) {
            '60' => 'alert_60_sent',
            '30' => 'alert_30_sent',
            '7' => 'alert_7_sent',
            'overdue' => 'overdue',
            default => DeadlineService::daysToExpiry($this->resource) < 0 ? 'overdue' : 'pending',
        };
    }
}
