<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\SolarOm\Domain\Enums\DefectType;

/**
 * A CEI EN 62446-3 radiometric report: the anomalies either as a JSON list or as CSV text.
 */
final class ImportThermographyRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'inspected_on' => ['required', 'date'],
            'code' => ['nullable', 'string', 'max:60', Rule::unique('solar_drone_thermography_inspections', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')],
            'operator' => ['nullable', 'string', 'max:160'],
            'drone_model' => ['nullable', 'string', 'max:120'],
            'report_reference' => ['nullable', 'string', 'max:160'],
            'defects' => ['required_without:csv', 'nullable', 'array', 'max:5000'],
            'defects.*.string_code' => ['nullable', 'string', 'max:40'],
            'defects.*.table_code' => ['nullable', 'string', 'max:30'],
            'defects.*.module_position_number' => ['nullable', 'integer', 'min:1'],
            'defects.*.serial_number' => ['nullable', 'string', 'max:80'],
            'defects.*.defect_type' => ['required', Rule::enum(DefectType::class)],
            'defects.*.max_temp_c' => ['nullable', 'numeric', 'between:-40,400'],
            'defects.*.delta_t_c' => ['nullable', 'numeric', 'between:0,300'],
            'defects.*.latitude' => ['nullable', 'numeric', 'between:-90,90'],
            'defects.*.longitude' => ['nullable', 'numeric', 'between:-180,180'],
            'defects.*.thermal_image_url' => ['nullable', 'string', 'max:500'],
            'defects.*.rgb_image_url' => ['nullable', 'string', 'max:500'],
            'csv' => ['required_without:defects', 'nullable', 'string', 'max:2000000'],
        ];
    }
}
