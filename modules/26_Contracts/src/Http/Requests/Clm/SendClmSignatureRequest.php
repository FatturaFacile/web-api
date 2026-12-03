<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Requests\Clm;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class SendClmSignatureRequest extends FormRequest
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
            'signer_name' => ['required', 'string', 'max:255'],
            'signer_email' => ['required', 'email', 'max:255'],
            'jurisdiction' => ['nullable', 'string', Rule::in(['eIDAS', 'ZertES'])],
        ];
    }
}
