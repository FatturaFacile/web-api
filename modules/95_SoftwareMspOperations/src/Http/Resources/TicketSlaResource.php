<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Application\Services\SlaService;
use Modules\SoftwareMspOperations\Application\Services\TicketLookup;
use Modules\SoftwareMspOperations\Models\MspTicketSla;

/**
 * The SLA timers of a ticket with their live snapshot.
 *
 * @mixin MspTicketSla
 */
final class TicketSlaResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $ticket = app(TicketLookup::class)->find((string) $this->ticket_id);
        $open = collect((array) $this->pauses)->first(static fn (array $pause): bool => empty($pause['to']));

        return [
            'id' => $this->id,
            'ticket_id' => $this->ticket_id,
            'ticket_number' => $ticket['number'] ?? null,
            'ticket_subject' => $ticket['subject'] ?? null,
            'msp_contract_id' => $this->msp_contract_id,
            'priority' => $this->priority->value,
            'phase' => $this->phase->value,
            'uses_business_hours' => $this->uses_business_hours,
            'started_at' => $this->started_at->toIso8601String(),
            'first_response_at' => $this->first_response_at?->toIso8601String(),
            'resolved_at' => $this->resolved_at?->toIso8601String(),
            'paused_at' => $open['from'] ?? null,
            'snapshot' => app(SlaService::class)->snapshot($this->resource)->toArray(),
        ];
    }
}
