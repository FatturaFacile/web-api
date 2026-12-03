<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Resources\Clm;

use Carbon\CarbonImmutable;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Contracts\Domain\Support\CancellationDeadlineCalculator;
use Modules\Contracts\Models\ContractAgreement;

/**
 * @mixin ContractAgreement
 */
final class ClmContractResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $today = CarbonImmutable::today();
        $daysLeft = CancellationDeadlineCalculator::daysRemaining($this->last_valid_cancellation_date, $today);
        $bucket = CancellationDeadlineCalculator::classifyBucket($this->last_valid_cancellation_date, $today);

        return [
            'id' => $this->id,
            'tenant_id' => $this->tenant_id,
            'legal_entity_id' => $this->legal_entity_id,
            'contract_number' => $this->contract_number,
            'title' => $this->title,
            'description' => $this->description,
            'counterparty_type' => $this->counterparty_type->value,
            'counterparty_id' => $this->counterparty_id,
            'counterparty_name' => $this->counterparty_name,
            'category' => $this->category->value,
            'effective_date' => $this->effective_date->toDateString(),
            'initial_end_date' => $this->initial_end_date?->toDateString(),
            'renewal_type' => $this->renewal_type->value,
            'renewal_term_months' => $this->renewal_term_months,
            'termination_notice_days' => $this->termination_notice_days,
            'last_valid_cancellation_date' => $this->last_valid_cancellation_date?->toDateString(),
            'days_until_cancellation_deadline' => $daysLeft,
            'radar_bucket' => $bucket,
            'total_contract_value' => (string) $this->total_contract_value,
            'consumed_contract_value' => (string) $this->consumed_contract_value,
            'remaining_value' => $this->remainingValue(),
            'burn_down_percentage' => $this->burnDownPercentage(),
            'currency' => $this->currency,
            'indexation_rule' => $this->indexation_rule->value,
            'indexation_percentage' => $this->indexation_percentage !== null ? (string) $this->indexation_percentage : null,
            'last_indexed_at' => $this->last_indexed_at?->toIso8601String(),
            'next_indexation_date' => $this->next_indexation_date?->toDateString(),
            'status' => $this->status->value,
            'requires_double_signature_art_1341' => (bool) $this->requires_double_signature_art_1341,
            'governing_law' => $this->governing_law->value,
            'owner_user_id' => $this->owner_user_id,
            'owner_name' => $this->whenLoaded('owner', fn (): ?string => $this->owner?->name),
            'dms_document_id' => $this->dms_document_id,
            'signature_envelope_id' => $this->signature_envelope_id,
            'primary_signed_at' => $this->primary_signed_at?->toIso8601String(),
            'double_signature_art_1341_signed_at' => $this->double_signature_art_1341_signed_at?->toIso8601String(),
            'notice_sent_date' => $this->notice_sent_date?->toDateString(),
            'notice_method' => $this->notice_method,
            'notice_protocol_reference' => $this->notice_protocol_reference,
            'notice_attachment_id' => $this->notice_attachment_id,
            'notice_is_late' => (bool) $this->notice_is_late,
            'current_version_number' => $this->current_version_number,
            'obligations_count' => $this->whenCounted('obligations'),
            'clauses_count' => $this->whenCounted('clauses'),
            'linked_records_count' => $this->whenCounted('linkedRecords'),
            'clauses' => ClmContractClauseResource::collection($this->whenLoaded('clauses')),
            'obligations' => ClmObligationResource::collection($this->whenLoaded('obligations')),
            'versions' => ClmVersionResource::collection($this->whenLoaded('versions')),
            'linked_records' => ClmLinkedRecordResource::collection($this->whenLoaded('linkedRecords')),
            'signature_workflows' => ClmSignatureWorkflowResource::collection($this->whenLoaded('signatureWorkflows')),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
