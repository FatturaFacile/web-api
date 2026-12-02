<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FxHedgingTreasury\Models\ComplianceFinding;

/**
 * Safe harbour audit trail entry.
 *
 * @mixin ComplianceFinding
 */
final class ComplianceFindingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'subject_type' => $this->subject_type,
            'subject_id' => $this->subject_id,
            'rule' => $this->rule,
            'status' => $this->status,
            'applied_rate' => $this->applied_rate === null ? null : (string) $this->applied_rate,
            'reference_rate' => $this->reference_rate === null ? null : (string) $this->reference_rate,
            'delta' => $this->delta === null ? null : (string) $this->delta,
            'hidden_distribution_base' => $this->hidden_distribution_base,
            'withholding_tax_amount' => $this->withholding_tax_amount,
            'blocked' => $this->blocked,
            'detail' => $this->detail,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
