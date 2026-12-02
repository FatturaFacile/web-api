<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

/**
 * One reading (rule_id, value, read_at, source) or a batch ("readings": [...], at most 500).
 */
final class RecordConditionReadingsRequest extends QmcRequest
{
    protected function prepareForValidation(): void
    {
        if (! $this->has('readings') && $this->has('rule_id')) {
            $this->merge(['readings' => [$this->only(['rule_id', 'value', 'read_at', 'source'])]]);
        }
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'readings' => ['required', 'array', 'min:1', 'max:500'],
            'readings.*.rule_id' => ['required', 'uuid', $this->ownRecord('qmc_condition_rules')],
            'readings.*.value' => ['required', 'numeric'],
            'readings.*.read_at' => ['nullable', 'date'],
            'readings.*.source' => ['nullable', 'string', 'max:30'],
        ];
    }
}
