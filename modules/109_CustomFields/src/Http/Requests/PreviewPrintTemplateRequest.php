<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CustomFields\Http\Requests\Concerns\TranslatesCustomFieldsValidation;
use Modules\CustomFields\Models\PrintTemplate;

/**
 * Live preview of a template: the unsaved template of the designer (`template`) or a saved one (`template_id`), rendered with sample data or with the real
 * document (`document_id`). `format` answers the PDF (default) or the HTML of the page.
 */
final class PreviewPrintTemplateRequest extends FormRequest
{
    use TranslatesCustomFieldsValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'document_type' => ['required', Rule::in(PrintTemplate::DOCUMENT_TYPES)],
            'template' => ['required_without:template_id', 'array'],
            'template_id' => ['required_without:template', 'nullable', 'uuid'],
            'document_id' => ['nullable', 'uuid'],
            'locale' => ['nullable', Rule::in(['it', 'de', 'fr', 'en'])],
            'format' => ['sometimes', Rule::in(['pdf', 'html'])],
        ];
    }
}
