<?php

declare(strict_types=1);

namespace Modules\Payroll\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Payroll\Models\PayrollFrontierMunicipality;

/**
 * @mixin PayrollFrontierMunicipality
 */
final class FrontierMunicipalityResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'istat_code' => $this->istat_code,
            'name' => $this->name,
            'province' => $this->province,
            'distance_km' => $this->distance_km === null ? null : (float) $this->distance_km,
            'in_border_zone' => $this->in_border_zone,
            'verified' => $this->verified,
            'is_generic' => $this->tenant_id === null,
        ];
    }
}
