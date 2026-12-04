<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OpenApiInvoice\Models\OaiCompanyConfiguration;

/**
 * @mixin OaiCompanyConfiguration
 */
final class ConfigurationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'country' => $this->country,
            'fiscal_id' => $this->fiscal_id,
            'remote_id' => $this->remote_id,
            'vat_id' => $this->vat_id,
            'name' => $this->name,
            'email' => $this->email,
            'active' => $this->active,
            'flags' => $this->flags ?? [],
            'address' => $this->address,
            'stores' => $this->stores ?? [],
            'api_configurations' => $this->api_configurations ?? [],
            'receipts_tax_code' => $this->receipts_tax_code,
            'annuaire' => $this->annuaire,
            'webhooks_registered_at' => $this->webhooks_registered_at?->toIso8601String(),
            'last_synced_at' => $this->last_synced_at?->toIso8601String(),
        ];
    }
}
