<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PoolWellness\Domain\Enums\VisitStatus;

/**
 * Reschedule, reassign or cancel a planned visit.
 */
final class UpdateVisitRequest extends FormRequest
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
            'scheduled_date' => ['nullable', 'date'],
            'technician_id' => ['nullable', 'uuid'],
            'crew_label' => ['nullable', 'string', 'max:60'],
            'status' => ['nullable', Rule::in([VisitStatus::CANCELLED->value])],
        ];
    }
}
