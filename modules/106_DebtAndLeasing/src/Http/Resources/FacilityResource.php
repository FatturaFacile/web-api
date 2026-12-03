<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DebtAndLeasing\Application\Services\FacilityService;
use Modules\DebtAndLeasing\Models\GuaranteeFacilityLine;
use Modules\DebtAndLeasing\Support\ContactLabel;

/**
 * @mixin GuaranteeFacilityLine
 */
final class FacilityResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'description' => $this->description,
            'issuer_bank_id' => $this->issuer_bank_id,
            'issuer_name' => ContactLabel::of($this->issuer),
            'currency' => $this->currency,
            'ceiling_amount' => bcadd((string) $this->ceiling_amount, '0', 2),
            'valid_from' => $this->valid_from?->toDateString(),
            'valid_until' => $this->valid_until?->toDateString(),
            'is_active' => $this->is_active,
        ] + app(FacilityService::class)->utilization($this->resource);
    }
}
