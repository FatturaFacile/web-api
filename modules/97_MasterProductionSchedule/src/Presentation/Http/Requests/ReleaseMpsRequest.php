<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Presentation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Validates or releases the plan to MRP, for the whole horizon or some items.
 */
final class ReleaseMpsRequest extends FormRequest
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
            'schedule_ids' => ['sometimes', 'array', 'max:500'],
            'schedule_ids.*' => ['uuid', 'distinct'],
            'acknowledge_warnings' => ['sometimes', 'boolean'],
        ];
    }
}
