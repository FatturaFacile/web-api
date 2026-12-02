<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\StrategicFinancialPlanning\Domain\Enums\AmortizationType;
use Modules\StrategicFinancialPlanning\Domain\Enums\RateBenchmark;

/**
 * Replaces the debt and leasing schedule.
 */
final class ReplaceDebtsRequest extends FormRequest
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
            'facilities' => ['present', 'array', 'max:100'],
            'facilities.*.name' => ['required', 'string', 'max:160'],
            'facilities.*.principal' => ['required', 'numeric', 'min:0', 'max:1000000000'],
            'facilities.*.start_month' => ['required', 'integer', 'min:1', 'max:60'],
            'facilities.*.duration_months' => ['required', 'integer', 'min:1', 'max:600'],
            'facilities.*.amortization' => ['required', Rule::in(AmortizationType::values())],
            'facilities.*.benchmark' => ['required', Rule::in(RateBenchmark::values())],
            'facilities.*.fixed_rate_pct' => ['nullable', 'numeric', 'min:0', 'max:30'],
            'facilities.*.spread_bps' => ['nullable', 'numeric', 'min:0', 'max:2000'],
        ];
    }
}
