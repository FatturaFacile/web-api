<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Application\Services\AssetService;
use Modules\SoftwareMspOperations\Application\Support\ContactName;
use Modules\SoftwareMspOperations\Models\CustomerItAsset;

/**
 * A configuration item of the customer CMDB.
 *
 * @mixin CustomerItAsset
 */
final class AssetResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $coverage = app(AssetService::class)->coverage($this->resource);

        return [
            'id' => $this->id,
            'customer_id' => $this->customer_id,
            'customer_name' => ContactName::of($this->customer),
            'asset_tag' => $this->asset_tag,
            'name' => $this->name,
            'asset_type' => $this->asset_type->value,
            'status' => $this->status->value,
            'criticality' => $this->criticality->value,
            'manufacturer' => $this->manufacturer,
            'model' => $this->model,
            'serial_number' => $this->serial_number,
            'hostname' => $this->hostname,
            'ip_address' => $this->ip_address,
            'location' => $this->location,
            'purchased_on' => $this->purchased_on?->toDateString(),
            'warranty_expires_on' => $this->warranty_expires_on?->toDateString(),
            'maintenance_expires_on' => $this->maintenance_expires_on?->toDateString(),
            'warranty_state' => $coverage['warranty_state']->value,
            'maintenance_state' => $coverage['maintenance_state']->value,
            'coverage_state' => $coverage['coverage_state']->value,
            'days_to_warranty_expiry' => $coverage['days_to_warranty_expiry'],
            'custom_attributes' => (object) ($this->custom_attributes ?? []),
            'notes' => $this->notes,
            'tickets_count' => (int) ($this->resource->getAttribute('tickets_count') ?? 0),
        ];
    }
}
