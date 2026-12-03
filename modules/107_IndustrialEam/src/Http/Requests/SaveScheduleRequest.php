<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;

/**
 * Statutory inspection schedule of an asset. When the interval, the body or the reference are left out, the defaults of the jurisdiction apply.
 */
final class SaveScheduleRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'asset_id' => [$required, 'uuid'],
            'jurisdiction' => ['nullable', Rule::in(Jurisdiction::values())],
            'inspection_type' => [$required, 'string', 'max:60'],
            'regulation_reference' => ['nullable', 'string', 'max:200'],
            'inspecting_body' => ['nullable', 'string', 'max:120'],
            'interval_months' => ['nullable', 'integer', 'min:1', 'max:600'],
            'last_inspected_on' => ['nullable', 'date_format:Y-m-d'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
