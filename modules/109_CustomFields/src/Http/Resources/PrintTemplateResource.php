<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CustomFields\Models\PrintTemplate;

/**
 * @mixin PrintTemplate
 */
final class PrintTemplateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $full = $request->routeIs('custom-fields.print-templates.show', 'custom-fields.print-templates.store', 'custom-fields.print-templates.update', 'custom-fields.print-templates.duplicate', 'custom-fields.print-templates.default');

        return [
            'id' => $this->id,
            'document_type' => $this->document_type,
            'code' => $this->code,
            'name' => $this->name,
            'description' => $this->description,
            'language' => $this->language,
            'brand' => $this->brand,
            'product_line' => $this->product_line,
            'page_format' => $this->page_format,
            'orientation' => $this->orientation,
            'is_default' => $this->is_default,
            'is_system' => $this->is_system,
            'is_active' => $this->is_active,
            'version' => $this->version,
            'margins' => (object) ($this->margins ?? []),
            'fonts' => (object) ($this->fonts ?? []),
            'palette' => (object) ($this->palette ?? []),
            'blocks' => $full ? $this->blocks : null,
            'custom_css' => $full ? $this->custom_css : null,
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
