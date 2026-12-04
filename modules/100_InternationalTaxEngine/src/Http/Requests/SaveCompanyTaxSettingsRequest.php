<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Cross-border settings of the company.
 */
final class SaveCompanyTaxSettingsRequest extends FormRequest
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
            'fiscal_country' => ['sometimes', 'string', Rule::in(['CH', 'IT'])],
            'vies_active' => ['sometimes', 'boolean'],
            'vat_identification_number' => ['sometimes', 'nullable', 'string', 'max:30'],
            'oss_voluntary_opt_in' => ['sometimes', 'boolean'],
            'ioss_registered' => ['sometimes', 'boolean'],
            'ioss_number' => ['sometimes', 'nullable', 'string', 'max:20'],
            'ch_mail_order_opt_in' => ['sometimes', 'boolean'],
            'ch_mail_order_registered_at' => ['sometimes', 'nullable', 'date_format:Y-m-d'],
        ];
    }
}
