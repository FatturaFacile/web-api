<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IntellectualProperty\Http\Resources\Concerns\CastsAttributes;
use Modules\IntellectualProperty\Models\IpFamily;

/**
 * @mixin IpFamily
 */
final class FamilyResource extends JsonResource
{
    use CastsAttributes;

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $model = $this->resource;
        $data = $this->attributesOf($model, ['oecd_nexus_ratio']);

        if ($model->relationLoaded('filings') || isset($model->filings_count)) {
            $data['filings_count'] = $model->filings_count ?? $model->filings->count();
        }

        return $data;
    }
}
