<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\ClinicBillingProfile;

/**
 * @mixin ClinicBillingProfile
 */
final class BillingProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'zsr_number' => $this->zsr_number,
            'gln' => $this->gln,
            'canton' => $this->canton,
            'structure_code' => $this->structure_code,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
