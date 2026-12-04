<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CollaborationWorkspace\Models\CalendarSyncBinding;

/**
 * A calendar binding of a user; the delta token stays on the server.
 *
 * @mixin CalendarSyncBinding
 */
final class CalendarBindingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'user_id' => $this->user_id,
            'provider' => $this->provider->value,
            'external_calendar_id' => $this->external_calendar_id,
            'external_calendar_name' => $this->external_calendar_name,
            'sync_direction' => $this->sync_direction->value,
            'sync_crm_meetings' => $this->sync_crm_meetings,
            'sync_field_service_visits' => $this->sync_field_service_visits,
            'sync_approved_leaves' => $this->sync_approved_leaves,
            'sync_tax_deadlines' => $this->sync_tax_deadlines,
            'last_synced_at' => $this->last_synced_at?->toIso8601String(),
            'last_sync_error' => $this->last_sync_error,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
