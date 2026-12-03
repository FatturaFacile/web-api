<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Single telemetry sample (top level) or a batch (`samples`) of an edge collector. The gateway is identified by id or code.
 */
final class IngestTelemetryRequest extends FormRequest
{
    private const array SAMPLE_RULES = [
        'recorded_at' => ['required', 'date'],
        'machine_status' => ['present'],
        'good_parts_counter' => ['nullable', 'numeric', 'min:0'],
        'scrap_parts_counter' => ['nullable', 'numeric', 'min:0'],
        'good_parts_delta' => ['nullable', 'numeric', 'min:0'],
        'scrap_parts_delta' => ['nullable', 'numeric', 'min:0'],
        'instant_power_kw' => ['nullable', 'numeric', 'min:0'],
        'cumulative_energy_kwh' => ['nullable', 'numeric', 'min:0'],
        'alarm_code' => ['nullable', 'string', 'max:60'],
        'work_order_number' => ['nullable', 'string', 'max:60'],
        'part_program_code' => ['nullable', 'string', 'max:120'],
        'sample_key' => ['nullable', 'string', 'max:120'],
        'raw_payload' => ['nullable', 'array'],
    ];

    public function authorize(): bool
    {
        return true;
    }

    public function isBatch(): bool
    {
        return $this->has('samples');
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $gateway = [
            'gateway_id' => ['required_without:gateway_code', 'nullable', 'uuid'],
            'gateway_code' => ['required_without:gateway_id', 'nullable', 'string', 'max:60'],
        ];

        if (! $this->isBatch()) {
            return $gateway + self::SAMPLE_RULES;
        }

        $rules = $gateway + ['samples' => ['required', 'array', 'min:1', 'max:5000']];

        foreach (self::SAMPLE_RULES as $field => $rule) {
            $rules['samples.*.'.$field] = $rule;
        }

        return $rules;
    }

    /**
     * @return list<array<string, mixed>>
     */
    public function sampleRows(): array
    {
        $validated = $this->validated();

        if ($this->isBatch()) {
            /** @var list<array<string, mixed>> $samples */
            $samples = $validated['samples'];

            return $samples;
        }

        return [array_diff_key($validated, array_flip(['gateway_id', 'gateway_code']))];
    }
}
