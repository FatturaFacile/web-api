<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\StrategicFinancialPlanning\Domain\Services\MonteCarloSimulator;
use Modules\StrategicFinancialPlanning\Http\Requests\Concerns\ValidatesDrivers;

/**
 * Monte Carlo run of a scenario: iterations (50 to 500), optional seed and the ad hoc driver changes of the workbench.
 */
final class MonteCarloRequest extends FormRequest
{
    use ValidatesDrivers;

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
            'iterations' => ['sometimes', 'integer', 'min:'.MonteCarloSimulator::MIN_ITERATIONS, 'max:'.MonteCarloSimulator::MAX_ITERATIONS],
            'seed' => ['sometimes', 'integer', 'min:1', 'max:2147483646'],
            'drivers' => ['sometimes', 'array'],
            'drivers.*' => ['numeric'],
        ];
    }
}
