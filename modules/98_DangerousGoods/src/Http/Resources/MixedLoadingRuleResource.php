<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DangerousGoods\Models\AdrMixedLoadingRule;

/**
 * @mixin AdrMixedLoadingRule
 */
final class MixedLoadingRuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'class_a' => $this->class_a,
            'class_b' => $this->class_b,
            'rule' => $this->rule->value,
            'reason_code' => $this->reason_code,
            'source' => $this->source->value,
            'is_global' => $this->tenant_id === null,
        ];
    }
}
