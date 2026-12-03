<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;

/**
 * @mixin PrintDocumentTemplate
 */
final class TemplateSummaryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'name' => $this->displayName(),
            'description' => $this->displayDescription(),
            'document_type' => $this->document_type->value,
            'page_size' => $this->page_size->value,
            'custom_width_mm' => $this->custom_width_mm === null ? null : (float) $this->custom_width_mm,
            'custom_height_mm' => $this->custom_height_mm === null ? null : (float) $this->custom_height_mm,
            'orientation' => $this->orientation->value,
            'letterhead_profile_id' => $this->letterhead_profile_id,
            'is_default_for_tenant' => $this->is_default_for_tenant,
            'is_active' => $this->is_active,
            'is_system' => $this->is_system || $this->tenant_id === null,
            'version_number' => $this->version_number,
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
