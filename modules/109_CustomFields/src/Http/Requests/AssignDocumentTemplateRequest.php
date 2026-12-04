<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\CustomFields\Http\Requests\Concerns\TranslatesCustomFieldsValidation;

/**
 * Per-document override of the print template (null clears it).
 */
final class AssignDocumentTemplateRequest extends FormRequest
{
    use TranslatesCustomFieldsValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'print_template_id' => ['present', 'nullable', 'uuid'],
        ];
    }
}
