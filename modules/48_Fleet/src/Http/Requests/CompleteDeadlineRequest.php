<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

/**
 * Closes a compliance deadline as completed.
 */
final class CompleteDeadlineRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
