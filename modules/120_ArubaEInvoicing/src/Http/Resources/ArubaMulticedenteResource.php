<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ArubaEInvoicing\Models\ArubaMulticedente;

/**
 * @mixin ArubaMulticedente
 */
final class ArubaMulticedenteResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'aruba_id' => $this->aruba_id,
            'country_code' => $this->country_code,
            'vat_code' => $this->vat_code,
            'description' => $this->description,
            'status' => $this->status,
            'used_space_kb' => $this->used_space_kb,
            'aruba_created_at' => $this->aruba_created_at?->toIso8601String(),
            'report' => $this->report,
            'synced_at' => $this->synced_at?->toIso8601String(),
        ];
    }
}
