<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IntellectualProperty\Http\Resources\Concerns\CastsAttributes;
use Modules\IntellectualProperty\Models\IpNationalFiling;

/**
 * @mixin IpNationalFiling
 */
final class FilingResource extends JsonResource
{
    use CastsAttributes;

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $model = $this->resource;
        $data = $this->attributesOf($model, []);

        if ($model->relationLoaded('family') && $model->family !== null) {
            $data['family'] = ['id' => (string) $model->family->id, 'code' => $model->family->code, 'title' => $model->family->title, 'ip_type' => $model->family->ip_type->value];
        }

        return $data;
    }
}
