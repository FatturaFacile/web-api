<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CustomFields\Http\Requests\Concerns\TranslatesCustomFieldsValidation;

/**
 * Import of a template exported as JSON (the envelope is validated in depth by the portability service). `strategy` decides what happens when a template
 * with the same code already exists: keep it (skip), import under a new code (rename) or replace it (replace).
 */
final class ImportPrintTemplateRequest extends FormRequest
{
    use TranslatesCustomFieldsValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'envelope' => ['required', 'array'],
            'strategy' => ['sometimes', Rule::in(['skip', 'rename', 'replace'])],
        ];
    }
}
