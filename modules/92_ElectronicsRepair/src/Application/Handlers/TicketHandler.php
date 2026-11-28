<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Handlers;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\ElectronicsRepair\Application\Services\CredentialVault;
use Modules\ElectronicsRepair\Domain\Enums\TicketStatus;
use Modules\ElectronicsRepair\Domain\Enums\WipeTrigger;
use Modules\ElectronicsRepair\Domain\Exceptions\RepairException;
use Modules\ElectronicsRepair\Models\LoanerDevice;
use Modules\ElectronicsRepair\Models\RepairTicket;

/**
 * Day to day changes of a ticket on the board: the kanban move, the quoted amount and promised time, the invoice link, the loaner and the
 * technician-only reveal of the credentials (every reveal is logged).
 */
final class TicketHandler
{
    public function __construct(private readonly CredentialVault $vault) {}

    /**
     * @throws RepairException ticket_not_found, status_change_refused
     */
    public function move(string $ticketId, TicketStatus $target): RepairTicket
    {
        return DB::transaction(function () use ($ticketId, $target): RepairTicket {
            $ticket = $this->lock($ticketId);

            if (! $ticket->status->canMoveTo($target)) {
                throw RepairException::because('status_change_refused', ['from' => $ticket->status->value, 'to' => $target->value]);
            }

            $ticket->forceFill(['status' => $target->value, 'ready_at' => $target === TicketStatus::IN_PROGRESS ? null : $ticket->ready_at])->save();

            // An abandoned device leaves the bench for good: the customer credentials do not outlive the repair.
            if ($target === TicketStatus::ABANDONED) {
                $this->vault->wipe($ticket, WipeTrigger::MANUAL, null);
            }

            return $ticket;
        });
    }

    /**
     * @param  array<string, mixed>  $data  quoted_amount, promised_minutes, esd_tray_number, problem_description, b2b_dealer_account_id
     *
     * @throws RepairException ticket_not_found, ticket_closed
     */
    public function update(string $ticketId, array $data): RepairTicket
    {
        return DB::transaction(function () use ($ticketId, $data): RepairTicket {
            $ticket = $this->lock($ticketId);

            if (! $ticket->status->isOpen()) {
                throw RepairException::because('ticket_closed');
            }

            $changes = array_intersect_key($data, array_flip(['quoted_amount', 'promised_minutes', 'esd_tray_number', 'problem_description', 'b2b_dealer_account_id']));

            if (isset($changes['promised_minutes'])) {
                $changes['estimated_completion_at'] = Carbon::now()->addMinutes((int) $changes['promised_minutes']);
            }

            $ticket->fill($changes)->save();

            return $ticket;
        });
    }

    /**
     * @throws RepairException ticket_not_found
     */
    public function attachInvoice(string $ticketId, string $invoiceId): RepairTicket
    {
        $ticket = $this->lock($ticketId);
        $ticket->forceFill(['invoice_id' => $invoiceId])->save();

        return $ticket;
    }

    /**
     * @throws RepairException ticket_not_found, ticket_closed, loaner_unavailable, ticket_has_loaner
     */
    public function assignLoaner(string $ticketId, string $loanerId): RepairTicket
    {
        return DB::transaction(function () use ($ticketId, $loanerId): RepairTicket {
            $ticket = $this->lock($ticketId);

            if (! $ticket->status->isOpen()) {
                throw RepairException::because('ticket_closed');
            }

            if ($ticket->loaner_device_id !== null) {
                throw RepairException::because('ticket_has_loaner');
            }

            $loaner = LoanerDevice::query()->whereKey($loanerId)->lockForUpdate()->first();

            if ($loaner === null || ! $loaner->isAvailable()) {
                throw RepairException::because('loaner_unavailable');
            }

            $loaner->forceFill(['current_ticket_id' => $ticket->id, 'assigned_at' => Carbon::now()])->save();
            $ticket->forceFill(['loaner_device_id' => $loaner->id])->save();

            return $ticket;
        });
    }

    /**
     * @throws RepairException ticket_not_found
     */
    public function returnLoaner(string $ticketId): RepairTicket
    {
        return DB::transaction(function () use ($ticketId): RepairTicket {
            $ticket = $this->lock($ticketId);

            if ($ticket->loaner_device_id !== null) {
                LoanerDevice::query()->whereKey($ticket->loaner_device_id)->update(['current_ticket_id' => null, 'assigned_at' => null]);
                $ticket->forceFill(['loaner_device_id' => null])->save();
            }

            return $ticket;
        });
    }

    /**
     * @return array{passcode: string|null, pattern: list<int>|null}
     *
     * @throws RepairException ticket_not_found, credentials_wiped
     */
    public function revealCredentials(string $ticketId, ?string $actorId): array
    {
        $ticket = RepairTicket::query()->find($ticketId) ?? throw RepairException::because('ticket_not_found', [], 404);

        if (! $ticket->hasStoredCredentials()) {
            throw RepairException::because('credentials_wiped');
        }

        return $this->vault->reveal($ticket, $actorId);
    }

    private function lock(string $ticketId): RepairTicket
    {
        return RepairTicket::query()->whereKey($ticketId)->lockForUpdate()->first() ?? throw RepairException::because('ticket_not_found', [], 404);
    }
}
