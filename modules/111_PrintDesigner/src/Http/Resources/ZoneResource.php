<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrintDesigner\Models\ProtectedRegulatoryZone;

/**
 * @mixin ProtectedRegulatoryZone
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
            'zone_type' => $this->zone_type->value,
            'locked_dimensions_mm' => $this->locked_dimensions_mm,
            'enforced_font_family' => $this->enforced_font_family,
            'perforation_scissors_line_enabled' => $this->perforation_scissors_line_enabled,
            'is_locked' => $this->is_locked,
        ];
    }
}
