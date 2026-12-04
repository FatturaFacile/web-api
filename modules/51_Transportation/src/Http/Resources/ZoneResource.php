<?php

declare(strict_types=1);

namespace Modules\Transportation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Transportation\Models\TmsZone;

/**
 * A rating zone with its postcode prefixes; a zone without tenant is a global reference zone (read only).
 *
 * @mixin TmsZone
 */
final class ZoneResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'country' => $this->country,
            'code' => $this->code,
            'name' => $this->name,
            'is_active' => $this->is_active,
            'is_global' => $this->tenant_id === null,
            'prefixes' => $this->whenLoaded('prefixes', fn (): array => $this->prefixes->map(static fn ($prefix): array => ['id' => $prefix->id, 'postcode_prefix' => $prefix->postcode_prefix])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
