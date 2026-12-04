<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Requests\Clm;

use Illuminate\Foundation\Http\FormRequest;

final class RenewAndIndexClmContractRequest extends FormRequest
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
            'new_end_date' => ['nullable', 'date'],
            'indexation_percentage' => ['nullable', 'numeric', 'min:-100', 'max:100'],
        ];
    }
}
