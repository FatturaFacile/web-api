<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PrintDesigner\Domain\Enums\Orientation;
use Modules\PrintDesigner\Domain\Enums\OutputFormat;
use Modules\PrintDesigner\Domain\Enums\PageSize;
use Modules\PrintDesigner\Domain\Enums\ZoneType;

/**
 * Preview of a template against a real document or the sample data, optionally with an unsaved draft layout.
 */
final class PreviewTemplateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'document_id' => ['nullable', 'uuid'],
            'language' => ['nullable', Rule::in(['it', 'de', 'fr', 'en'])],
            'format' => ['nullable', Rule::enum(OutputFormat::class)],
            'draft' => ['nullable', 'array'],
            'draft.layout_schema_json' => ['sometimes', 'array'],
            'draft.layout_schema_json.elements' => ['required_with:draft.layout_schema_json', 'array', 'max:400'],
            'draft.css_print_styles' => ['sometimes', 'nullable', 'string', 'max:20000'],
            'draft.page_size' => ['sometimes', Rule::enum(PageSize::class)],
            'draft.orientation' => ['sometimes', Rule::enum(Orientation::class)],
            'draft.custom_width_mm' => ['sometimes', 'nullable', 'numeric', 'min:20', 'max:500'],
            'draft.custom_height_mm' => ['sometimes', 'nullable', 'numeric', 'min:20', 'max:1000'],
            'draft.protected_zones' => ['sometimes', 'array', 'max:2'],
            'draft.protected_zones.*.zone_type' => ['required', Rule::enum(ZoneType::class)],
            'draft.protected_zones.*.perforation_scissors_line_enabled' => ['sometimes', 'boolean'],
            'draft.protected_zones.*.enforced_font_family' => ['sometimes', Rule::in(['Liberation Sans', 'Arial', 'Helvetica'])],
            'draft.protected_zones.*.is_locked' => ['sometimes', 'boolean'],
        ];
    }
}
