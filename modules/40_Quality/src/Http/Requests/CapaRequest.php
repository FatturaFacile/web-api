<?php

declare(strict_types=1);

namespace Modules\Quality\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\Quality\Models\QmsCapaAction;

/**
 * Raising (POST) or editing (PUT) a corrective or preventive action with its root cause reference and the planned
 * delayed effectiveness verification (date, delay in days and criteria).
 */
final class CapaRequest extends QualityFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $rules = $this->forMethod([
            'title' => ['required', 'string', 'max:190'],
            'description' => ['nullable', 'string', 'max:4000'],
            'owner_id' => ['required', 'uuid', $this->member()],
            'due_date' => ['required', 'date'],
            'effectiveness_check_due_date' => ['nullable', 'date'],
            'root_cause_analysis_id' => ['nullable', 'uuid', $this->ownRow('qms_rca_analyses')],
            'verification_criteria' => ['nullable', 'string', 'max:4000'],
            'verification_delay_days' => ['nullable', 'integer', 'min:1', 'max:1095'],
            'implementation_notes' => ['nullable', 'string', 'max:4000'],
        ]);

        if ($this->isMethod('PUT')) {
            return $rules;
        }

        unset($rules['implementation_notes']);
        $rules['effectiveness_check_due_date'] = ['nullable', 'date', 'after_or_equal:due_date'];

        return $rules + [
            'nonconformity_id' => ['nullable', 'uuid'],
            'type' => ['nullable', Rule::in(QmsCapaAction::Types)],
        ];
    }
}
