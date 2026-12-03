<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Resources;

use Carbon\CarbonImmutable;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\HumanResources\Models\EmployeeResidencePermit;

/**
 * @property EmployeeResidencePermit $resource
 */
final class ResidencePermitResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $permit = $this->resource;

        return [
            'id' => $permit->id,
            'employee_id' => $permit->employee_id,
            'permit_type' => $permit->permit_type->value,
            'permit_number' => $permit->permit_number,
            'issued_on' => $permit->issued_on?->toDateString(),
            'expires_on' => $permit->expires_on?->toDateString(),
            'renewal_requested' => $permit->renewal_requested,
            'renewal_requested_on' => $permit->renewal_requested_on?->toDateString(),
            'is_expired' => $permit->isExpiredAt(CarbonImmutable::today()),
            'notes' => $permit->notes,
        ];
    }
}
