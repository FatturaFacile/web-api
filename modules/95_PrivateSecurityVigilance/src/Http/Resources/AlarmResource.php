<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrivateSecurityVigilance\Models\AlarmIntervention;

/**
 * @mixin AlarmIntervention
 */
final class AlarmResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'report_number' => $this->report_number,
            'customer_id' => $this->customer_id,
            'site_id' => $this->site_id,
            'vigilance_contract_id' => $this->vigilance_contract_id,
            'guard_shift_schedule_id' => $this->guard_shift_schedule_id,
            'assigned_guard_id' => $this->assigned_guard_id,
            'dispatched_by_operator_id' => $this->dispatched_by_operator_id,
            'alarm_zone' => $this->alarm_zone,
            'alarm_type' => $this->alarm_type->value,
            'alarm_received_at' => $this->alarm_received_at->toIso8601String(),
            'guard_dispatched_at' => $this->guard_dispatched_at?->toIso8601String(),
            'guard_arrived_at' => $this->guard_arrived_at?->toIso8601String(),
            'intervention_closed_at' => $this->intervention_closed_at?->toIso8601String(),
            'dispatch_reaction_seconds' => $this->dispatch_reaction_seconds === null ? null : (int) $this->dispatch_reaction_seconds,
            'travel_seconds' => $this->travel_seconds === null ? null : (int) $this->travel_seconds,
            'total_response_minutes' => $this->total_response_minutes === null ? null : (float) $this->total_response_minutes,
            'sla_target_minutes' => $this->sla_target_minutes === null ? null : (int) $this->sla_target_minutes,
            'sla_met' => $this->sla_met,
            'outcome' => $this->outcome?->value,
            'police_notified' => $this->police_notified,
            'police_case_number' => $this->police_case_number,
            'findings_summary' => $this->findings_summary,
            'photo_attachments' => $this->photo_attachments,
            'customer_signer_name' => $this->customer_signer_name,
            'signed_at' => $this->signed_at?->toIso8601String(),
            'billable_extra_callout' => $this->billable_extra_callout,
            'billed_invoice_id' => $this->billed_invoice_id,
            'is_signed' => $this->signed_at !== null,
            // The signature image is heavy: only the single report carries it.
            'customer_signature_data' => $this->when($request->route('id') !== null, $this->customer_signature_data),
            'site' => $this->whenLoaded('site', fn (): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code]),
            'guard' => $this->whenLoaded('securityGuard', fn (): ?array => $this->securityGuard === null ? null : ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number]),
            'contract' => $this->whenLoaded('contract', fn (): ?array => $this->contract === null ? null : ['id' => (string) $this->contract->id, 'contract_code' => $this->contract->contract_code, 'sla_target_minutes' => $this->contract->sla_target_minutes]),
        ];
    }
}
