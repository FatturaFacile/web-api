<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Validator;
use Modules\IndustrialEam\Domain\Enums\CounterSource;

/**
 * Counter ingestion: absolute values or increments of the running hours and strokes, and the latest IoT metrics.
 */
final class CounterReadingRequest extends FormRequest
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
            'running_hours' => ['nullable', 'numeric', 'min:0'],
            'running_hours_delta' => ['nullable', 'numeric', 'min:0'],
            'cycles_stroke' => ['nullable', 'integer', 'min:0'],
            'cycles_stroke_delta' => ['nullable', 'integer', 'min:0'],
            'iot_metrics' => ['nullable', 'array'],
            'iot_metrics.*' => ['numeric'],
            'source' => ['required', Rule::in(CounterSource::values())],
            'recorded_at' => ['nullable', 'date'],
        ];
    }

    /**
     * At least one counter or one IoT metric must be given.
     */
    public function withValidator(Validator $validator): void
    {
        $validator->after(function (Validator $validator): void {
            $given = array_filter([
                $this->input('running_hours'), $this->input('running_hours_delta'), $this->input('cycles_stroke'), $this->input('cycles_stroke_delta'),
            ], static fn (mixed $value): bool => $value !== null);

            if ($given === [] && empty($this->input('iot_metrics'))) {
                $validator->errors()->add('running_hours', __('validation.required', ['attribute' => __('validation_attributes.running_hours')]));
            }
        });
    }
}
