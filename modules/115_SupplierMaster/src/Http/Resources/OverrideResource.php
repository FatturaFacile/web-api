<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierMaster\Models\PoOverride;

/**
 * @property PoOverride $resource
 */
final class OverrideResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $override = $this->resource;

        return [
            'id' => (string) $override->id,
            'supplier_id' => (string) $override->supplier_id,
            'actions' => $override->actions,
            'reason' => $override->reason,
            'valid_until' => $override->valid_until?->toDateString(),
            'granted_by' => $override->granted_by,
            'granted_at' => $override->created_at?->toIso8601String(),
            'revoked_at' => $override->revoked_at?->toIso8601String(),
            'active' => $override->revoked_at === null && ($override->valid_until === null || $override->valid_until->toDateString() >= now()->toDateString()),
        ];
    }
}
