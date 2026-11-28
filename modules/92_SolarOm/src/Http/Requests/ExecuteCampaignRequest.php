<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\SolarOm\Domain\Enums\CleaningMethod;

/**
 * The execution log of a campaign: date, method, the rinse water conductivity (microsiemens per centimetre) and the final cost.
 */
final class ExecuteCampaignRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'executed_on' => ['required', 'date', 'before_or_equal:today'],
            'cleaning_method' => ['nullable', Rule::enum(CleaningMethod::class)],
            'water_conductivity_us_cm' => ['nullable', 'numeric', 'min:0', 'max:5000'],
            'cost' => ['nullable', 'numeric', 'min:0', 'max:99999999'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
