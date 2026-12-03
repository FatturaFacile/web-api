<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\Orientation;
use Modules\PrintDesigner\Domain\Enums\PageSize;
use Modules\PrintDesigner\Domain\Enums\ZoneType;

/**
 * Create or replace a print template (also used to validate a draft without storing it).
 */
final class SaveTemplateRequest extends FormRequest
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
            'name' => ['required', 'string', 'max:160'],
            'description' => ['nullable', 'string', 'max:2000'],
            'document_type' => ['required', Rule::enum(DocumentType::class)],
            'page_size' => ['required', Rule::enum(PageSize::class)],
            'custom_width_mm' => ['nullable', 'numeric', 'min:20', 'max:500', Rule::requiredIf(fn (): bool => $this->input('page_size') === PageSize::CUSTOM_LABEL->value)],
            'custom_height_mm' => ['nullable', 'numeric', 'min:20', 'max:1000', Rule::requiredIf(fn (): bool => $this->input('page_size') === PageSize::CUSTOM_LABEL->value)],
            'orientation' => ['sometimes', Rule::enum(Orientation::class)],
            'letterhead_profile_id' => ['nullable', 'uuid'],
            'layout_schema_json' => ['required', 'array'],
            'layout_schema_json.elements' => ['required', 'array', 'max:400'],
            'css_print_styles' => ['nullable', 'string', 'max:20000'],
            'is_default_for_tenant' => ['sometimes', 'boolean'],
            'is_active' => ['sometimes', 'boolean'],
            'change_summary' => ['nullable', 'string', 'max:255'],
            'protected_zones' => ['sometimes', 'array', 'max:2'],
            'protected_zones.*.zone_type' => ['required', Rule::enum(ZoneType::class)],
            'protected_zones.*.perforation_scissors_line_enabled' => ['sometimes', 'boolean'],
            'protected_zones.*.enforced_font_family' => ['sometimes', Rule::in(['Liberation Sans', 'Arial', 'Helvetica'])],
            'protected_zones.*.is_locked' => ['sometimes', 'boolean'],
        ];
    }
}
