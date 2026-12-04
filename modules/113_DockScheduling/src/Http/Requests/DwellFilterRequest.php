<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\Rule;
use Modules\DockScheduling\Domain\Enums\LiabilityClassification;
use Modules\DockScheduling\Models\DockAppointment;

final class DwellFilterRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('viewAny', DockAppointment::class);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'date_from' => ['nullable', 'date_format:Y-m-d'],
            'date_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:date_from'],
            'carrier' => ['nullable', 'string', 'max:160'],
            'liability' => ['nullable', Rule::in(LiabilityClassification::values())],
            'page' => ['nullable', 'integer', 'min:1'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:200'],
        ];
    }
}
