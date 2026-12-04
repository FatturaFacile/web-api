<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GroupConsolidation\Models\ConsAccountMapping;

/**
 * @mixin ConsAccountMapping
 */
final class MappingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'node_id' => $this->node_id !== null ? (string) $this->node_id : null,
            'source_account_code' => $this->source_account_code,
            'group_account_code' => $this->group_account_code,
            'ic_tag' => $this->ic_tag?->value,
            'counterparty_node_id' => $this->counterparty_node_id !== null ? (string) $this->counterparty_node_id : null,
        ];
    }
}
