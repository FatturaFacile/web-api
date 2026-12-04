<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CollaborationWorkspace\Domain\Enums\SyncDirection;

/**
 * A user changes the direction or the record kinds of a calendar binding.
 */
final class UpdateCalendarBindingRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'sync_direction' => ['sometimes', 'string', Rule::in(array_map(static fn (SyncDirection $direction): string => $direction->value, SyncDirection::cases()))],
            'sync_crm_meetings' => ['sometimes', 'boolean'],
            'sync_field_service_visits' => ['sometimes', 'boolean'],
            'sync_approved_leaves' => ['sometimes', 'boolean'],
            'sync_tax_deadlines' => ['sometimes', 'boolean'],
        ];
    }
}
