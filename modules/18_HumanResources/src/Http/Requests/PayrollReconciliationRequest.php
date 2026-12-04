<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\HumanResources\Services\Reconciliation\AnomalyCode;

/**
 * The month of the payroll reconciliation, from the route, and the filters of the anomaly list. Module access is checked by
 * the route middleware (module.access:hr).
 */
class PayrollReconciliationRequest extends FormRequest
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
            'year' => ['required', 'integer', 'between:2000,2100'],
            'month' => ['required', 'integer', 'between:1,12'],
            'severity' => ['sometimes', 'nullable', Rule::in([AnomalyCode::Blocking, AnomalyCode::Warning])],
            'code' => ['sometimes', 'nullable', Rule::in(array_map(static fn (AnomalyCode $code): string => $code->value, AnomalyCode::cases()))],
            'employee_id' => ['sometimes', 'nullable', 'uuid'],
            'page' => ['sometimes', 'integer', 'min:1'],
            'per_page' => ['sometimes', 'integer', 'between:1,200'],
        ];
    }

    public function year(): int
    {
        return (int) $this->route('year');
    }

    public function month(): int
    {
        return (int) $this->route('month');
    }

    protected function prepareForValidation(): void
    {
        $this->merge(['year' => $this->route('year'), 'month' => $this->route('month')]);
    }
}
