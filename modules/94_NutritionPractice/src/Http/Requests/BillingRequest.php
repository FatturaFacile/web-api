<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\NutritionPractice\Domain\Enums\ServiceKind;
use Modules\NutritionPractice\Http\Requests\Concerns\NutritionRules;

/**
 * Preview or create the invoice of a patient. Italy: fee lines (or the price of a care package), the service kind (healthcare exempt under art. 10 n. 18
 * or wellness taxable) and the traceable payment flag of the Sistema TS. Switzerland: tariff 590 services.
 */
final class BillingRequest extends FormRequest
{
    use NutritionRules;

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
            'care_package_id' => ['nullable', 'uuid', $this->inTenant('nutrition_care_packages')],
            'service_kind' => ['nullable', Rule::enum(ServiceKind::class)],
            'payment_traceable' => ['nullable', 'boolean'],
            'lines' => ['nullable', 'array', 'max:50'],
            'lines.*.description' => ['required', 'string', 'max:255'],
            'lines.*.amount' => ['required', 'numeric', 'min:0.01', 'max:1000000'],
            'services' => ['nullable', 'array', 'max:50'],
            'services.*.code' => ['required', 'string', Rule::in(array_keys((array) config('nutrition_practice.switzerland.tariff_590')))],
            'services.*.units' => ['nullable', 'integer', 'min:1', 'max:200'],
            'services.*.quantity' => ['nullable', 'integer', 'min:1', 'max:100'],
        ];
    }
}
