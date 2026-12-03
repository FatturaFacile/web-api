<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Requests\Clm;

use Illuminate\Foundation\Http\FormRequest;

final class SignClmDoubleArt1341Request extends FormRequest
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
            'acknowledged_clause_ids' => ['required', 'array', 'min:1'],
            'acknowledged_clause_ids.*' => ['uuid'],
            'acknowledgment_confirmed' => ['required', 'boolean'],
            'acknowledgment_text' => ['nullable', 'string', 'max:2000'],
            'signer_name' => ['nullable', 'string', 'max:255'],
        ];
    }
}
