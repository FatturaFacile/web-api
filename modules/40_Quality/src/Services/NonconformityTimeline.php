<?php

declare(strict_types=1);

namespace Modules\Quality\Services;

use Illuminate\Support\Str;
use Modules\Quality\Models\QmsNonconformity;
use Modules\Quality\Models\QmsNonconformityEvent;

/**
 * Activity timeline of a non-conformity shown in the workspace. Payloads hold ids, statuses and counts, never free
 * text of people (the immutable audit ledger remains the legal record).
 */
final class NonconformityTimeline
{
    /**
     * @param  array<string, mixed>  $payload
     */
    public function record(?QmsNonconformity $nonconformity, string $event, ?string $actorId, array $payload = [], ?string $from = null, ?string $to = null): void
    {
        if ($nonconformity === null) {
            return;
        }

        QmsNonconformityEvent::create([
            'tenant_id' => $nonconformity->tenant_id,
            'nonconformity_id' => $nonconformity->id,
            'seq' => ((int) QmsNonconformityEvent::withTrashed()->where('nonconformity_id', $nonconformity->id)->max('seq')) + 1,
            'event' => $event,
            'from_status' => $from,
            'to_status' => $to,
            'actor_id' => $actorId !== null && Str::isUuid($actorId) ? $actorId : null,
            'payload' => $payload === [] ? null : $payload,
        ]);
    }
}
