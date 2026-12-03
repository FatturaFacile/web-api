<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Scenario comparison: optional subset of the scenarios of the plan.
 */
final class CompareRequest extends FormRequest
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
            'scenario_ids' => ['sometimes', 'array', 'max:20'],
            'scenario_ids.*' => ['uuid'],
        ];
    }
}
