<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\NutritionPractice\Domain\Enums\Jurisdiction;
use Modules\NutritionPractice\Domain\Enums\PractitionerCategory;

/**
 * Fiscal profile of the practice: Italy (ENPAB / ENPAM, wellness VAT, stamp duty, Sistema TS) or Switzerland (ZSR, GLN, canton, tax point value).
 */
final class BillingProfileRequest extends FormRequest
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
            'jurisdiction' => ['sometimes', Rule::enum(Jurisdiction::class)],
            'practitioner_category' => ['sometimes', Rule::enum(PractitionerCategory::class)],
            'cassa_rate_override' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'wellness_vat_rate' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'bollo_charged_to_patient' => ['sometimes', 'boolean'],
            'sistema_ts_enabled' => ['sometimes', 'boolean'],
            'professional_register_number' => ['nullable', 'string', 'max:60'],
            'zsr_number' => ['nullable', 'string', 'regex:/^[A-Za-z]\d{6}$/'],
            'gln' => ['nullable', 'string', 'regex:/^\d{13}$/'],
            'canton' => ['nullable', 'string', Rule::in((array) config('nutrition_practice.switzerland.cantons'))],
            'tax_point_value' => ['nullable', 'numeric', 'min:0.01', 'max:10'],
        ];
    }
}
