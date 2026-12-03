<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Resources\Clm;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Contracts\Models\ContractLinkedRecord;

/**
 * @mixin ContractLinkedRecord
 */
final class ClmLinkedRecordResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'contract_id' => $this->contract_id,
            'module_code' => $this->module_code->value,
            'linked_entity_type' => $this->linked_entity_type,
            'linked_entity_id' => $this->linked_entity_id,
            'external_reference' => $this->external_reference,
            'committed_amount' => (string) $this->committed_amount,
            'consumed_amount' => (string) $this->consumed_amount,
            'currency' => $this->currency,
            'sync_indexation' => (bool) $this->sync_indexation,
            'last_synced_at' => $this->last_synced_at?->toIso8601String(),
        ];
    }
}
