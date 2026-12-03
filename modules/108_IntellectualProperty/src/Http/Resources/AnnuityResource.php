<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IntellectualProperty\Http\Resources\Concerns\CastsAttributes;
use Modules\IntellectualProperty\Models\IpAnnuitySchedule;

/**
 * @mixin IpAnnuitySchedule
 */
final class AnnuityResource extends JsonResource
{
    use CastsAttributes;

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $model = $this->resource;
        $data = $this->attributesOf($model, ['official_fee_amount', 'attorney_fee_amount', 'late_surcharge_amount']);

        $data['total_due_amount'] = round((float) $model->official_fee_amount + (float) $model->attorney_fee_amount, 2);

        if ($model->relationLoaded('filing') && $model->filing !== null) {
            $data['filing'] = [
                'id' => (string) $model->filing->id, 'ip_family_id' => (string) $model->filing->ip_family_id, 'jurisdiction_office' => $model->filing->jurisdiction_office->value,
                'country_code' => $model->filing->country_code, 'application_number' => $model->filing->application_number,
            ];
        }

        return $data;
    }
}
