<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Requests\Clm;

use Illuminate\Foundation\Http\FormRequest;

final class SignClmPrimaryRequest extends FormRequest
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
            'signer_name' => ['nullable', 'string', 'max:255'],
        ];
    }
}
