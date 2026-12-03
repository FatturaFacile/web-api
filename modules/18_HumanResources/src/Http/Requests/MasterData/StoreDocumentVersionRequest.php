<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests\MasterData;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * A new file version of a contract, amendment or payslip of the personnel file (multipart/form-data).
 */
final class StoreDocumentVersionRequest extends FormRequest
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
            'file' => ['required', 'file', 'max:20480', 'mimes:pdf,jpg,jpeg,png,doc,docx,odt,txt'],
            'title' => ['sometimes', 'string', 'max:200'],
            'issue_date' => ['sometimes', 'nullable', 'date_format:Y-m-d'],
            'expiry_date' => ['sometimes', 'nullable', 'date_format:Y-m-d', Rule::when($this->filled('issue_date'), 'after_or_equal:issue_date')],
        ];
    }
}
