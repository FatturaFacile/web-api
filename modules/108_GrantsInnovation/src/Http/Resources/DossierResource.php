<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GrantsInnovation\Models\Transition50Dossier;

/**
 * @mixin Transition50Dossier
 */
final class DossierResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'project_id' => filled($this->project_id) ? (string) $this->project_id : null,
            'fixed_asset_id' => filled($this->fixed_asset_id) ? (string) $this->fixed_asset_id : null,
            'iot_device_id' => filled($this->iot_device_id) ? (string) $this->iot_device_id : null,
            'investment_amount' => is_numeric($this->investment_amount) ? (float) $this->investment_amount : null,
            'pv_investment_amount' => is_numeric($this->pv_investment_amount) ? (float) $this->pv_investment_amount : null,
            'energy_reduction_facility_pct' => is_numeric($this->energy_reduction_facility_pct) ? (float) $this->energy_reduction_facility_pct : null,
            'energy_reduction_process_pct' => is_numeric($this->energy_reduction_process_pct) ? (float) $this->energy_reduction_process_pct : null,
            'energy_savings_tep' => is_numeric($this->energy_savings_tep) ? (float) $this->energy_savings_tep : null,
            'energy_reduction_tier' => $this->energy_reduction_tier->value,
            'pv_module_enea_registry_tier' => $this->pv_module_enea_registry_tier->value,
            'pv_bonus_amount' => is_numeric($this->pv_bonus_amount) ? (float) $this->pv_bonus_amount : null,
            'calculated_tax_credit_rate' => is_numeric($this->calculated_tax_credit_rate) ? (float) $this->calculated_tax_credit_rate : null,
            'calculated_tax_credit_amount' => is_numeric($this->calculated_tax_credit_amount) ? (float) $this->calculated_tax_credit_amount : null,
            'gse_ex_ante_protocol' => $this->gse_ex_ante_protocol,
            'gse_ex_ante_date' => $this->gse_ex_ante_date?->toDateString(),
            'gse_ex_ante_status' => $this->gse_ex_ante_status->value,
            'interconnection_date' => $this->interconnection_date?->toDateString(),
            'interconnection_verified' => $this->interconnection_verified,
            'gse_ex_post_protocol' => $this->gse_ex_post_protocol,
            'gse_ex_post_date' => $this->gse_ex_post_date?->toDateString(),
            'gse_ex_post_status' => $this->gse_ex_post_status->value,
            'auditor_certification_ref' => $this->auditor_certification_ref,
            'auditor_certification_date' => $this->auditor_certification_date?->toDateString(),
            'auditor_certified' => $this->auditor_certified,
            'compliance_pillars_state' => $this->compliance_pillars_state,
            'status' => $this->status->value,
            'closed_at' => $this->closed_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'project' => $this->whenLoaded('project', fn (): array => ['id' => (string) $this->project->id, 'code' => $this->project->code, 'title' => $this->project->title, 'cup_code' => $this->project->cup_code]),
        ];
    }
}
