<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityMaintenance\Models\Inspection;

/**
 * Starts an inspection from an active inspection plan.
 */
final class StartInspectionRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'plan_id' => ['required', 'uuid', $this->ownRecord('qmc_inspection_plans')],
            'lot_number' => ['sometimes', 'nullable', 'string', 'max:80'],
            'serial_number' => ['sometimes', 'nullable', 'string', 'max:80'],
            'reference_type' => ['sometimes', 'nullable', Rule::in(Inspection::ReferenceTypes)],
            'reference_id' => ['sometimes', 'nullable', 'string', 'max:64'],
            'reference_label' => ['sometimes', 'nullable', 'string', 'max:200'],
            'inspector_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')],
            'quantity_inspected' => ['sometimes', 'nullable', 'numeric', 'min:0'],
            'auto_ncr' => ['sometimes', 'boolean'],
        ];
    }
}
