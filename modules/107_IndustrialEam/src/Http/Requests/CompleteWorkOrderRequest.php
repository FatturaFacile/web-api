<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;

/**
 * Completion of a work order: the ISO 14224 failure code and the root cause, the labor and vendor costs, the digital signatures of the operator and the
 * technician and, for a statutory inspection, the outcome and the inspector.
 */
final class CompleteWorkOrderRequest extends FormRequest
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
            'failure_code_iso14224' => ['nullable', 'string', 'max:40'],
            'root_cause_analysis' => ['nullable', 'string', 'max:5000'],
            'resolution_notes' => ['nullable', 'string', 'max:5000'],
            'internal_labor_hours' => ['required', 'numeric', 'min:0', 'max:100000'],
            'internal_labor_cost' => ['nullable', 'numeric', 'min:0'],
            'external_vendor_cost' => ['nullable', 'numeric', 'min:0'],
            'operator_signature' => ['required', 'string', 'min:2', 'max:200'],
            'technician_signature' => ['required', 'string', 'min:2', 'max:200'],
            'inspection_outcome' => ['nullable', Rule::in(InspectionOutcome::values())],
            'inspection_type' => ['nullable', 'string', 'max:60'],
            'inspector_name' => ['nullable', 'string', 'max:160'],
            'inspector_license_or_body' => ['nullable', 'string', 'max:160'],
            'next_mandatory_inspection_date' => ['nullable', 'date_format:Y-m-d'],
            'checklist_results' => ['nullable', 'array'],
            'machine_restarted_at' => ['nullable', 'date'],
        ];
    }
}
