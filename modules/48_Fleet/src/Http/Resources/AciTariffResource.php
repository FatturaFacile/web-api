<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Fleet\Models\FleetAciTariff;

/**
 * A tariff of the ACI tables: a shared reference row or one of the company.
 *
 * @mixin FleetAciTariff
 */
final class AciTariffResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'make' => $this->make,
            'model' => $this->model,
            'powertrain_type' => $this->powertrain_type,
            'tariff_year' => $this->tariff_year,
            'tariff_per_km' => $this->tariff_per_km,
            'source' => $this->source,
            'is_global' => $this->tenant_id === null,
        ];
    }
}
