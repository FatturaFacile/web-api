<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Resources;

use Carbon\CarbonImmutable;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SolarOm\Domain\Services\ComplianceCalendar;
use Modules\SolarOm\Models\ComplianceSchedule;

/**
 * @mixin ComplianceSchedule
 */
final class ComplianceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'plant_id' => $this->plant_id,
            'compliance_type' => $this->compliance_type,
            'due_date' => $this->due_date->toDateString(),
            'days_left' => app(ComplianceCalendar::class)->daysLeft(CarbonImmutable::parse($this->due_date), CarbonImmutable::today()),
            'last_completed_date' => $this->last_completed_date?->toDateString(),
            'completed_on' => $this->completed_on?->toDateString(),
            'certificate_number' => $this->certificate_number,
            'assigned_technician' => $this->assigned_technician,
            'work_order_id' => $this->work_order_id,
            'status' => $this->status,
            'submitted_at' => $this->submitted_at?->toIso8601String(),
            'portal_reference' => $this->portal_reference,
            'invoice_id' => $this->invoice_id,
            'notes' => $this->notes,
            'plant' => $this->whenLoaded('plant', fn (): array => ['id' => $this->plant->id, 'code' => $this->plant->code, 'name' => $this->plant->name, 'country' => $this->plant->country]),
        ];
    }
}
