<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Resources\Clm;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Contracts\Models\ContractAgreementClause;

/**
 * @mixin ContractAgreementClause
 */
final class ClmContractClauseResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'contract_id' => $this->contract_id,
            'clause_template_id' => $this->clause_template_id,
            'clause_code' => $this->clause_code,
            'category' => $this->category->value,
            'title' => $this->title,
            'body' => $this->body,
            'is_onerous_art_1341' => (bool) $this->is_onerous_art_1341,
            'is_custom_override' => (bool) $this->is_custom_override,
            'clause_version' => $this->clause_version,
            'sort_order' => $this->sort_order,
            'art_1341_acknowledged_at' => $this->art_1341_acknowledged_at?->toIso8601String(),
            'art_1341_acknowledged_by' => $this->art_1341_acknowledged_by,
        ];
    }
}
