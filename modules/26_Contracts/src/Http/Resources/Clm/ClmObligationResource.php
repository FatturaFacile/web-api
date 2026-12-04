<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Resources\Clm;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Contracts\Models\ClmContractObligation;

/**
 * @mixin ClmContractObligation
 */
final class ClmObligationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'contract_id' => $this->contract_id,
            'contract_number' => $this->whenLoaded('contract', fn (): ?string => $this->contract?->contract_number),
            'contract_title' => $this->whenLoaded('contract', fn (): ?string => $this->contract?->title),
            'title' => $this->title,
            'description' => $this->description,
            'obligation_type' => $this->obligation_type->value,
            'owner_user_id' => $this->owner_user_id,
            'owner_name' => $this->whenLoaded('owner', fn (): ?string => $this->owner?->name),
            'due_date' => $this->due_date->toDateString(),
            'recurrence_rule' => $this->recurrence_rule,
            'status' => $this->status->value,
            'completed_at' => $this->completed_at?->toIso8601String(),
            'completed_by_user_id' => $this->completed_by_user_id,
            'evidence_document_id' => $this->evidence_document_id,
            'completion_notes' => $this->completion_notes,
            'parent_obligation_id' => $this->parent_obligation_id,
        ];
    }
}
