<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityMaintenance\Models\Inspection;

/**
 * Completes an inspection. override_status (approvers only) replaces the computed disposition and needs disposition_notes.
 */
final class CompleteInspectionRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'auto_ncr' => ['sometimes', 'boolean'],
            'override_status' => ['sometimes', 'nullable', Rule::in(Inspection::FinalStatuses)],
            'disposition_notes' => ['sometimes', 'nullable', 'string', 'max:5000'],
            'quantity_inspected' => ['sometimes', 'nullable', 'numeric', 'min:0'],
            'quantity_rejected' => ['sometimes', 'nullable', 'numeric', 'min:0'],
        ];
    }
}
