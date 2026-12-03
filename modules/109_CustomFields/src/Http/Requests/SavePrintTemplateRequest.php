<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Requests;

use Illuminate\Contracts\Validation\Validator;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CustomFields\Application\Print\BlockRegistry;
use Modules\CustomFields\Application\Services\CustomFieldsDictionary;
use Modules\CustomFields\Http\Requests\Concerns\TranslatesCustomFieldsValidation;
use Modules\CustomFields\Models\PrintTemplate;

/**
 * Create (POST) or update (PUT) of a print template: page setup, brand palette, fonts, the ordered blocks and the custom CSS.
 */
final class SavePrintTemplateRequest extends FormRequest
{
    use TranslatesCustomFieldsValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'document_type' => [$this->isMethod('POST') ? 'required' : 'sometimes', Rule::in(PrintTemplate::DOCUMENT_TYPES)],
            'code' => ['sometimes', 'nullable', 'string', 'regex:/^[a-z0-9][a-z0-9_-]{0,79}$/'],
            'name' => ['required', 'string', 'max:160'],
            'description' => ['nullable', 'string', 'max:2000'],
            'language' => ['nullable', Rule::in(['it', 'de', 'fr', 'en'])],
            'brand' => ['nullable', 'string', 'max:120'],
            'product_line' => ['nullable', 'string', 'max:120'],
            'page_format' => ['sometimes', Rule::in(['A4', 'A5', 'Letter', 'Legal'])],
            'orientation' => ['sometimes', Rule::in(['portrait', 'landscape'])],
            'margins' => ['nullable', 'array'],
            'margins.top' => ['nullable', 'numeric', 'between:0,80'],
            'margins.right' => ['nullable', 'numeric', 'between:0,80'],
            'margins.bottom' => ['nullable', 'numeric', 'between:0,80'],
            'margins.left' => ['nullable', 'numeric', 'between:0,80'],
            'fonts' => ['nullable', 'array'],
            'fonts.body' => ['nullable', 'string', 'regex:/^[A-Za-z0-9 \-]{1,60}$/'],
            'fonts.heading' => ['nullable', 'string', 'regex:/^[A-Za-z0-9 \-]{1,60}$/'],
            'fonts.source' => ['nullable', Rule::in(['system', 'google'])],
            'fonts.size' => ['nullable', 'numeric', 'between:6,24'],
            'palette' => ['nullable', 'array'],
            'palette.primary' => ['nullable', 'regex:/^#[0-9a-fA-F]{6}$/'],
            'palette.secondary' => ['nullable', 'regex:/^#[0-9a-fA-F]{6}$/'],
            'palette.accent' => ['nullable', 'regex:/^#[0-9a-fA-F]{6}$/'],
            'blocks' => ['required', 'array', 'max:60'],
            'blocks.*.id' => ['required', 'string', 'max:64'],
            'blocks.*.type' => ['required', 'string', Rule::in(BlockRegistry::types())],
            'blocks.*.props' => ['nullable', 'array'],
            'blocks.*.style' => ['nullable', 'array'],
            'blocks.*.visibility' => ['nullable', 'array'],
            'custom_css' => ['nullable', 'string', 'max:20000'],
            'is_default' => ['sometimes', 'boolean'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }

    public function after(): array
    {
        return [function (Validator $validator): void {
            if ($validator->errors()->isNotEmpty()) {
                return;
            }

            $type = $this->input('document_type') ?? PrintTemplate::query()->whereKey($this->route('id'))->value('document_type');

            if (! is_string($type)) {
                return;
            }

            foreach (BlockRegistry::unsupported($type, (array) $this->input('blocks')) as $position) {
                $validator->errors()->add('blocks.'.$position.'.type', app(CustomFieldsDictionary::class)->error('block_not_allowed', ['type' => (string) $this->input('blocks.'.$position.'.type')]));
            }
        }];
    }
}
