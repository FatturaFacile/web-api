<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Handlers;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\ElectronicsRepair\Application\Commands\DeliverDeviceAndZeroWipeCredentialsCommand;
use Modules\ElectronicsRepair\Application\Services\CredentialVault;
use Modules\ElectronicsRepair\Domain\Enums\TicketStatus;
use Modules\ElectronicsRepair\Domain\Enums\WipeTrigger;
use Modules\ElectronicsRepair\Domain\Exceptions\RepairException;
use Modules\ElectronicsRepair\Models\LoanerDevice;
use Modules\ElectronicsRepair\Models\RepairTicket;
use Modules\ElectronicsRepair\Models\WipeLog;

/**
 * Handover of the device: the PIN and the pattern are wiped for good (with the immutable proof row), the loaner comes back and the ticket is
 * closed. The same wipe runs when the invoice of the ticket is issued (see WipeCredentialsOnInvoicePosted).
 */
final class DeliveryHandler
{
    public function __construct(private readonly CredentialVault $vault) {}

    /**
     * @return array{ticket: RepairTicket, wipe: WipeLog|null}
     *
     * @throws RepairException ticket_not_found, ticket_not_ready
     */
    public function handle(DeliverDeviceAndZeroWipeCredentialsCommand $command): array
    {
        return DB::transaction(function () use ($command): array {
            $ticket = RepairTicket::query()->whereKey($command->ticketId)->lockForUpdate()->first() ?? throw RepairException::because('ticket_not_found', [], 404);

            if ($ticket->status !== TicketStatus::READY_FOR_PICKUP) {
                throw RepairException::because('ticket_not_ready', ['status' => $ticket->status->value]);
            }

            $wipe = $this->vault->wipe($ticket, WipeTrigger::DELIVERY, $command->actorId);

            if ($ticket->loaner_device_id !== null) {
                LoanerDevice::query()->whereKey($ticket->loaner_device_id)->update(['current_ticket_id' => null, 'assigned_at' => null]);
            }

            $ticket->forceFill([
                'status' => TicketStatus::DELIVERED->value,
                'delivered_at' => Carbon::now(),
                'invoice_id' => $command->invoiceId ?? $ticket->invoice_id,
            ])->save();

            return ['ticket' => $ticket->refresh(), 'wipe' => $wipe];
        });
    }

    /**
     * The invoice of the ticket is out: wipe the credentials of the tickets that asked for the automatic wipe, whatever their status.
     */
    public function wipeForInvoice(string $invoiceId): int
    {
        $count = 0;

        foreach (RepairTicket::query()->where('invoice_id', $invoiceId)->where('auto_wipe_on_pickup', true)->get() as $ticket) {
            if ($this->vault->wipe($ticket, WipeTrigger::INVOICE, null) !== null) {
                $count++;
            }
        }

        return $count;
    }
}
