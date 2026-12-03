<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

/**
 * Measurements of an inspection; with complete=true the inspection is evaluated and closed.
 */
final class RecordMeasurementsRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'measurements' => ['required', 'array', 'min:1', 'max:2000'],
            'measurements.*.parameter_id' => ['required', 'uuid', $this->ownRow('qi_check_parameters')],
            'measurements.*.sample_index' => ['sometimes', 'integer', 'min:1'],
            'measurements.*.measured_value' => ['nullable', 'numeric'],
            'measurements.*.passed' => ['nullable', 'boolean'],
            'measurements.*.note' => ['nullable', 'string', 'max:500'],
            'complete' => ['sometimes', 'boolean'],
        ];
    }
}
