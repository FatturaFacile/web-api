<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CollaborationWorkspace\Domain\Enums\CalendarProvider;
use Modules\CollaborationWorkspace\Domain\Enums\SyncDirection;

/**
 * A user binds one of their Outlook 365 or Google calendars to the ERP.
 */
final class StoreCalendarBindingRequest extends FormRequest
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
            'provider' => ['required', 'string', Rule::in(array_map(static fn (CalendarProvider $provider): string => $provider->value, CalendarProvider::cases()))],
            'external_calendar_id' => ['required', 'string', 'max:255'],
            'external_calendar_name' => ['nullable', 'string', 'max:255'],
            'sync_direction' => ['sometimes', 'string', Rule::in(array_map(static fn (SyncDirection $direction): string => $direction->value, SyncDirection::cases()))],
            'sync_crm_meetings' => ['sometimes', 'boolean'],
            'sync_field_service_visits' => ['sometimes', 'boolean'],
            'sync_approved_leaves' => ['sometimes', 'boolean'],
            'sync_tax_deadlines' => ['sometimes', 'boolean'],
        ];
    }
}
