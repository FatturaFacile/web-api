<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\PlanStatus;

/**
 * Updates the basics of a plan (jurisdiction override, horizon, status).
 */
final class UpdatePlanRequest extends FormRequest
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
            'name' => ['sometimes', 'string', 'max:160'],
            'description' => ['nullable', 'string', 'max:2000'],
            'jurisdiction' => ['sometimes', Rule::in(Jurisdiction::values())],
            'currency' => ['sometimes', Rule::in(['EUR', 'CHF'])],
            'fx_chf_eur' => ['nullable', 'numeric', 'min:0.01', 'max:10'],
            'horizon_months' => ['sometimes', 'integer', 'min:12', 'max:60'],
            'start_month' => ['sometimes', 'date'],
            'status' => ['sometimes', Rule::in(PlanStatus::values())],
        ];
    }
}
