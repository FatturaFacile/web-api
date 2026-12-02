<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\ClinicTariffCode;

/**
 * @mixin ClinicTariffCode
 */
final class TariffCodeResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'system' => $this->system,
            'code' => $this->code,
            'label_key' => $this->label_key,
            'points' => (float) $this->points,
            'fixed_amount' => $this->fixed_amount === null ? null : (float) $this->fixed_amount,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
