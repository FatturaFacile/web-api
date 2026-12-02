<?php

declare(strict_types=1);

namespace Modules\Quality\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * Planning (schedule) or recording (verify) the delayed effectiveness check of a CAPA action.
 */
final class CapaVerificationRequest extends QualityFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        if ($this->routeIs('api.v1.quality.capa.schedule-verification')) {
            return [
                'effectiveness_check_due_date' => ['nullable', 'date_format:Y-m-d', 'required_without:verification_delay_days'],
                'verification_delay_days' => ['nullable', 'integer', 'min:1', 'max:1095'],
                'verification_criteria' => ['nullable', 'string', 'max:4000'],
            ];
        }

        return [
            'result' => ['required', Rule::in(['effective', 'not_effective'])],
            'notes' => ['nullable', 'string', 'max:4000'],
            'raise_follow_up' => ['nullable', 'boolean'],
            'follow_up_due_date' => ['nullable', 'date_format:Y-m-d'],
        ];
    }
}
