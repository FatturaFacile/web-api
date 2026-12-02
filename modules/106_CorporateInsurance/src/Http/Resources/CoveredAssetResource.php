<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CorporateInsurance\Models\CoveredAsset;

/**
 * @mixin CoveredAsset
 */
final class CoveredAssetResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'policy_id' => $this->policy_id,
            'asset_type' => $this->asset_type->value,
            'asset_id' => $this->asset_id,
            'asset_label' => $this->asset_label,
            'declared_value' => (float) $this->declared_value,
            'sub_limit' => $this->sub_limit === null ? null : (float) $this->sub_limit,
            'coverage_start' => $this->coverage_start->toDateString(),
            'coverage_end' => $this->coverage_end?->toDateString(),
        ];
    }
}
