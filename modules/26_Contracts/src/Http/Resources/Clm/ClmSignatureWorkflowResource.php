<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Resources\Clm;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Contracts\Models\ContractESignatureWorkflow;

/**
 * @mixin ContractESignatureWorkflow
 */
final class ClmSignatureWorkflowResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'contract_id' => $this->contract_id,
            'contract_version_id' => $this->contract_version_id,
            'envelope_id' => $this->envelope_id,
            'governing_law' => $this->governing_law->value,
            'jurisdiction' => $this->jurisdiction,
            'requires_double_signature_art_1341' => (bool) $this->requires_double_signature_art_1341,
            'onerous_clause_ids' => $this->onerous_clause_ids ?? [],
            'onerous_clause_summary' => $this->onerous_clause_summary ?? [],
            'status' => $this->status,
            'signer_name' => $this->signer_name,
            'signer_email' => $this->signer_email,
            'primary_signature_signed_at' => $this->primary_signature_signed_at?->toIso8601String(),
            'primary_signature_hash' => $this->primary_signature_hash,
            'double_signature_signed_at' => $this->double_signature_signed_at?->toIso8601String(),
            'double_signature_hash' => $this->double_signature_hash,
            'double_signature_acknowledgment_text' => $this->double_signature_acknowledgment_text,
            'sent_at' => $this->sent_at?->toIso8601String(),
            'completed_at' => $this->completed_at?->toIso8601String(),
        ];
    }
}
