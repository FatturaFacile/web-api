<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Listeners;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\ServiceManagement\Events\HelpdeskTicketChanged;
use Modules\ServiceManagement\Models\Ticket;
use Modules\SoftwareMspOperations\Application\Services\SlaService;
use Throwable;

/**
 * Drives the MSP SLA timers from the helpdesk ticket life cycle: the clock starts when a ticket of a customer with an SLA contract is opened, the first
 * public staff reply is the first response, waiting for the customer stops the clock, resolving completes it. A failure never blocks the helpdesk.
 */
final class TicketSlaListener
{
    public function __construct(private readonly SlaService $sla, private readonly TenantContext $tenantContext) {}

    public function handle(HelpdeskTicketChanged $event): void
    {
        if (($event->payload['source'] ?? null) === 'msp') {
            return;
        }

        $tenant = Tenant::query()->find($event->tenantId);

        if ($tenant === null) {
            return;
        }

        try {
            $this->tenantContext->runWithTenant($tenant, function () use ($event): void {
                match ($event->type) {
                    HelpdeskTicketChanged::Created => $this->started($event),
                    HelpdeskTicketChanged::Replied => $this->replied($event),
                    HelpdeskTicketChanged::StatusChanged => $this->statusChanged($event),
                    default => null,
                };
            });
        } catch (Throwable $exception) {
            report($exception);
        }
    }

    private function started(HelpdeskTicketChanged $event): void
    {
        $ticket = Ticket::query()->find($event->ticketId);

        if ($ticket !== null) {
            $this->sla->start($ticket);
        }
    }

    private function replied(HelpdeskTicketChanged $event): void
    {
        if (($event->payload['author_type'] ?? null) === 'staff' && ($event->payload['visibility'] ?? 'public') === 'public') {
            $this->sla->recordFirstResponse($event->ticketId, now());
        }
    }

    private function statusChanged(HelpdeskTicketChanged $event): void
    {
        $to = (string) ($event->payload['to'] ?? '');

        if ($to === '') {
            return;
        }

        // A ticket that was not tracked yet (the contract was signed after it was opened) starts now, then follows the status.
        if ($this->sla->forTicketOrNull($event->ticketId) === null) {
            $ticket = Ticket::query()->find($event->ticketId);

            if ($ticket === null || $this->sla->start($ticket) === null) {
                return;
            }
        }

        $this->sla->onStatusChanged($event->ticketId, isset($event->payload['from']) ? (string) $event->payload['from'] : null, $to, now());
    }
}
