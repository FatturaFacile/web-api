<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Observability\Domain\Enums\StatusComponent;

/**
 * Schedules a maintenance window announced on the public status page (no component means the whole platform).
 */
final class SaveMaintenanceWindowRequest extends FormRequest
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
            'title' => ['required', 'string', 'max:190'],
            'message' => ['nullable', 'string', 'max:4000'],
            'components' => ['sometimes', 'array', 'max:5'],
            'components.*' => ['string', Rule::in(StatusComponent::values())],
            'starts_at' => ['required', 'date'],
            'ends_at' => ['required', 'date', 'after:starts_at'],
        ];
    }
}
