<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PublicAdministration\Models\IpaOffice;

/**
 * @mixin IpaOffice
 */
final class IpaOfficeResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'office_code' => $this->office_code,
            'office_name' => $this->office_name,
            'administration_code' => $this->administration_code,
            'administration_name' => $this->administration_name,
            'fiscal_code' => $this->fiscal_code,
            'city' => $this->city,
            'province' => $this->province,
            'pec' => $this->pec,
            'is_healthcare' => (bool) $this->is_healthcare,
            'e_invoicing_active' => (bool) $this->e_invoicing_active,
            'split_payment_applicable' => $this->split_payment_applicable,
            'status' => $this->status,
            'source' => $this->source,
            'synced_at' => $this->synced_at?->toIso8601String(),
        ];
    }
}
