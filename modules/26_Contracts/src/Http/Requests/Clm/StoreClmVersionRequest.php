<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Requests\Clm;

use Illuminate\Foundation\Http\FormRequest;

final class StoreClmVersionRequest extends FormRequest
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
            'change_summary' => ['required', 'string', 'max:500'],
            'diff_payload' => ['nullable', 'array'],
            'document_file_id' => ['nullable', 'uuid'],
        ];
    }
}
