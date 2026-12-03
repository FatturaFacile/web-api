<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityMaintenance\Models\InspectionResult;

/**
 * Records (idempotently) the results of characteristics of an inspection, measured with an optional calibrated instrument.
 */
final class RecordInspectionResultsRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'instrument_id' => ['sometimes', 'nullable', 'uuid', $this->ownRecord('qms_instruments')],
            'results' => ['required', 'array', 'min:1', 'max:200'],
            'results.*.characteristic_code' => ['required', 'string', 'max:60', 'distinct'],
            'results.*.measured_value' => ['nullable', 'numeric'],
            'results.*.defect_count' => ['nullable', 'integer', 'min:0'],
            'results.*.qualitative_result' => ['nullable', Rule::in(InspectionResult::QualitativeResults)],
            'results.*.instrument_id' => ['nullable', 'uuid', $this->ownRecord('qms_instruments')],
            'results.*.measured_at' => ['nullable', 'date'],
            'results.*.notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
