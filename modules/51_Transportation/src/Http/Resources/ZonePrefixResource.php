<?php

declare(strict_types=1);

namespace Modules\Transportation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Transportation\Models\TmsZonePrefix;

/**
 * A postcode prefix of a rating zone.
 *
 * @mixin TmsZonePrefix
 */
final class ZonePrefixResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'zone_id' => $this->zone_id,
            'country' => $this->country,
            'postcode_prefix' => $this->postcode_prefix,
            'is_global' => $this->tenant_id === null,
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
