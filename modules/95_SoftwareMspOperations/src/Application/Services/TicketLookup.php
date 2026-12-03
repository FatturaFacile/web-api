<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use Modules\ServiceManagement\Models\Ticket;

/**
 * Number, subject and status of helpdesk tickets for the MSP lists, looked up once per ticket and request.
 */
final class TicketLookup
{
    /** @var array<string, array{number: string|null, subject: string|null, status: string|null}|null> */
    private array $cache = [];

    /**
     * @param  list<string>  $ids
     */
    public function preload(array $ids): void
    {
        $missing = array_values(array_diff(array_unique($ids), array_keys($this->cache)));

        if ($missing === []) {
            return;
        }

        foreach (Ticket::query()->whereIn('id', $missing)->get(['id', 'ticket_number', 'subject', 'status']) as $ticket) {
            $this->cache[(string) $ticket->id] = ['number' => $ticket->ticket_number, 'subject' => $ticket->getAttribute('subject'), 'status' => $ticket->getAttribute('status')];
        }

        foreach ($missing as $id) {
            $this->cache[$id] ??= null;
        }
    }

    /**
     * @return array{number: string|null, subject: string|null, status: string|null}|null
     */
    public function find(string $id): ?array
    {
        $this->preload([$id]);

        return $this->cache[$id] ?? null;
    }

    public function numberOf(string $id): ?string
    {
        return $this->find($id)['number'] ?? null;
    }
}
