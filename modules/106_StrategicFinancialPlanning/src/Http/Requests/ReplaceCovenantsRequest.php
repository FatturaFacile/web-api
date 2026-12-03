<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\StrategicFinancialPlanning\Domain\Enums\CovenantCode;

/**
 * Replaces the bank covenant thresholds of a plan.
 */
final class ReplaceCovenantsRequest extends FormRequest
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
            'thresholds' => ['present', 'array', 'max:20'],
            'thresholds.*.code' => ['required', Rule::in(CovenantCode::values()), 'distinct'],
            'thresholds.*.comparator' => ['required', Rule::in(['min', 'max'])],
            'thresholds.*.threshold' => ['required', 'numeric', 'min:-1000000000', 'max:1000000000'],
            'thresholds.*.warning_margin' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'thresholds.*.is_active' => ['nullable', 'boolean'],
        ];
    }
}
