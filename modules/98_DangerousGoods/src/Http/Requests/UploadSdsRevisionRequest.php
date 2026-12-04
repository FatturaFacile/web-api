<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Upload a revision of the safety data sheet (PDF) of a product, in one language.
 */
final class UploadSdsRevisionRequest extends FormRequest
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
            'file' => ['required', 'file', 'mimes:pdf', 'max:'.(int) config('dangerous_goods.sds.max_file_kilobytes', 20480)],
            'language' => ['required', 'string', Rule::in((array) config('dangerous_goods.languages'))],
            'version_number' => ['nullable', 'string', 'regex:/^\d+(\.\d+){0,2}$/', 'max:12'],
            'revision_date' => ['required', 'date'],
            'effective_date' => ['nullable', 'date', 'after_or_equal:revision_date'],
            'reach_compliant' => ['sometimes', 'boolean'],
            'opchim_compliant' => ['sometimes', 'boolean'],
            'is_extended_sds' => ['sometimes', 'boolean'],
            'change_summary' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
