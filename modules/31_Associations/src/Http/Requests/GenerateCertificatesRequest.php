<?php

declare(strict_types=1);

namespace Modules\Associations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\Associations\Support\TenantRules;

final class GenerateCertificatesRequest extends FormRequest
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
            'year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'donor_ids' => ['sometimes', 'nullable', 'array', 'max:1000'],
            'donor_ids.*' => ['uuid', TenantRules::exists('assoc_donors')],
            'issued_on' => ['sometimes', 'date', 'before_or_equal:today'],
        ];
    }
}
