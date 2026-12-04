<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

/**
 * Running hours and/or cycle count of an asset (never lower than the previous value).
 */
final class RecordMeterRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'operating_hours' => ['required_without:cycle_count', 'nullable', 'numeric', 'min:0', 'max:999999999999'],
            'cycle_count' => ['required_without:operating_hours', 'nullable', 'integer', 'min:0'],
            'read_at' => ['sometimes', 'nullable', 'date'],
            'notes' => ['sometimes', 'nullable', 'string', 'max:500'],
        ];
    }
}
