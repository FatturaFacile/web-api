<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CorporateInsurance\Domain\Enums\ClaimStatus;
use Modules\CorporateInsurance\Models\CorporateClaim;

/**
 * @mixin CorporateClaim
 */
final class ClaimResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $outstanding = in_array($this->status, [ClaimStatus::Approved, ClaimStatus::PartiallySettled], true)
            ? bcsub((string) $this->net_indemnity_expected, (string) $this->indemnity_collected, 2)
            : '0.00';

        return [
            'id' => $this->id,
            'policy_id' => $this->policy_id,
            'claim_number' => $this->claim_number,
            'dossier_code' => $this->dossier_code,
            'direction' => $this->direction->value,
            'status' => $this->status->value,
            'asset_type' => $this->asset_type?->value,
            'asset_id' => $this->asset_id,
            'asset_label' => $this->asset_label,
            'event_date' => $this->event_date->toDateString(),
            'notified_at' => $this->notified_at?->toDateString(),
            'description' => $this->description,
            'location' => $this->location,
            'authority_report' => $this->authority_report ?? [],
            'attachments' => array_map(static fn (array $item): array => array_diff_key($item, ['path' => 1]), $this->attachments ?? []),
            'currency' => $this->currency,
            'initial_damage_estimate' => (float) $this->initial_damage_estimate,
            'cost_center_id' => $this->cost_center_id,
            'repair_order_reference' => $this->repair_order_reference,
            'appraisal_recognized_amount' => $this->appraisal_recognized_amount === null ? null : (float) $this->appraisal_recognized_amount,
            'appraisal_date' => $this->appraisal_date?->toDateString(),
            'loss_adjuster_name' => $this->loss_adjuster_name,
            'deductible_applied' => (float) $this->deductible_applied,
            'uncovered_applied' => (float) $this->uncovered_applied,
            'net_indemnity_expected' => (float) $this->net_indemnity_expected,
            'indemnity_collected' => (float) $this->indemnity_collected,
            'indemnity_outstanding' => (float) $outstanding,
            'repair_cost_total' => (float) ($this->repair_cost_total ?? 0),
            'appraisal_fee_total' => (float) ($this->appraisal_fee_total ?? 0),
            'receivable_journal_entry_id' => $this->receivable_journal_entry_id,
            'approved_at' => $this->approved_at?->toDateString(),
            'closed_at' => $this->closed_at?->toDateString(),
            'rejection_reason' => $this->rejection_reason,
            'policy' => $this->whenLoaded('policy', fn (): array => [
                'id' => (string) $this->policy->id,
                'policy_number' => $this->policy->policy_number,
                'insurer_name' => $this->policy->insurer_name,
                'category' => $this->policy->category->value,
            ]),
            'costs' => ClaimCostResource::collection($this->whenLoaded('costs')),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
