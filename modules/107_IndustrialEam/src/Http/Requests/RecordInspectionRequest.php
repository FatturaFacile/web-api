<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;

/**
 * An inspection written into the safety register by hand.
 */
final class RecordInspectionRequest extends FormRequest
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
            'asset_id' => ['required', 'uuid'],
            'jurisdiction' => ['nullable', Rule::in(Jurisdiction::values())],
            'inspection_type' => ['required', 'string', 'max:60'],
            'outcome' => ['required', Rule::in(InspectionOutcome::values())],
            'checklist_template_code' => ['nullable', 'string', 'max:60'],
            'checklist_results' => ['nullable', 'array'],
            'next_mandatory_inspection_date' => ['nullable', 'date_format:Y-m-d'],
            'inspector_name' => ['required', 'string', 'max:160'],
            'inspector_license_or_body' => ['nullable', 'string', 'max:160'],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
