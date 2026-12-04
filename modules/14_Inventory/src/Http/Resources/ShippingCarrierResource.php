<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Inventory\Models\ShippingCarrier;

/**
 * A carrier without its credentials: only the names of the credential keys that are set are shown, so the settings
 * screen can tell a stored secret from an empty field without the secret ever leaving the server.
 *
 * @mixin ShippingCarrier
 */
final class ShippingCarrierResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $credentials = (array) $this->credentials;

        return [
            'id' => $this->id,
            'tenant_id' => $this->tenant_id,
            'code' => $this->code,
            'name' => $this->name,
            'driver' => $this->driver,
            'contract_number' => $this->contract_number,
            'tracking_url_template' => $this->tracking_url_template,
            'is_active' => (bool) $this->is_active,
            'configured_credentials' => array_keys(array_filter($credentials, static fn (mixed $value): bool => $value !== null && $value !== '' && $value !== [])),
            'sender' => is_array($credentials['sender'] ?? null) ? $credentials['sender'] : null,
            'base_url' => $credentials['base_url'] ?? null,
            'service_code' => $credentials['service_code'] ?? null,
            'label_format' => $credentials['label_format'] ?? null,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
