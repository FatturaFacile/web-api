<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class UploadLotCoaRequest extends FormRequest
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
            'file' => ['required', 'file', 'max:10240', 'mimes:pdf,png,jpg,jpeg'],
            'coa_reference' => ['nullable', 'string', 'max:150'],
            'certification_scheme' => ['nullable', 'string', 'max:100'],
            'certification_date' => ['nullable', 'date'],
        ];
    }
}
