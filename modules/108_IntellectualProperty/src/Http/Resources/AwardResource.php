<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IntellectualProperty\Http\Resources\Concerns\CastsAttributes;
use Modules\IntellectualProperty\Models\IpInventorAward;

/**
 * @mixin IpInventorAward
 */
final class AwardResource extends JsonResource
{
    use CastsAttributes;

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $model = $this->resource;
        $data = $this->attributesOf($model, ['contribution_percentage', 'award_amount']);

        return $data;
    }
}
