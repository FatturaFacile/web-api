<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FiscalEngine\Models\FiscalRule;

/**
 * @mixin FiscalRule
 */
final class FiscalRuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'scope' => $this->tenant_id === null ? 'global' : 'company',
            'country' => $this->country,
            'rule_type' => $this->rule_type,
            'code' => $this->code,
            'value_decimal' => $this->decimal(6),
            'value' => $this->value,
            'valid_from' => $this->valid_from->toDateString(),
            'valid_to' => $this->valid_to?->toDateString(),
            'is_active' => $this->is_active,
            'legal_reference' => $this->legal_reference,
            'notes' => $this->notes,
        ];
    }
}
