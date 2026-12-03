<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\HumanResources\Models\TimeBankEntry;

/**
 * @property TimeBankEntry $resource
 */
final class TimeBankEntryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $entry = $this->resource;

        return [
            'id' => $entry->id,
            'employee_id' => $entry->user_id,
            'entry_type' => $entry->entry_type,
            'minutes' => $entry->minutes,
            'hours' => round($entry->minutes / 60, 2),
            'effective_date' => $entry->effective_date->toDateString(),
            'expires_on' => $entry->expires_on?->toDateString(),
            'source_key' => $entry->source_key,
            'capped_minutes' => $entry->capped_minutes,
            'reason' => $entry->reason,
            'actor_id' => $entry->actor_id,
            'actor_name' => $entry->actor_name,
            'created_at' => $entry->created_at?->toIso8601String(),
        ];
    }
}
