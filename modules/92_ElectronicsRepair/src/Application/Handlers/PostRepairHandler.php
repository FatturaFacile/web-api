<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Handlers;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\ElectronicsRepair\Application\Commands\CompletePostRepairDiagnosticsNotifyCustomerAndWipePasscodeCommand;
use Modules\ElectronicsRepair\Application\Services\CustomerNotifier;
use Modules\ElectronicsRepair\Domain\Enums\ChecklistPhase;
use Modules\ElectronicsRepair\Domain\Enums\TicketStatus;
use Modules\ElectronicsRepair\Domain\Exceptions\RepairException;
use Modules\ElectronicsRepair\Domain\ValueObjects\DiagnosticPoints;
use Modules\ElectronicsRepair\Models\DiagnosticChecklist;
use Modules\ElectronicsRepair\Models\PartVariant;
use Modules\ElectronicsRepair\Models\RepairTicket;
use Modules\ElectronicsRepair\Models\TicketPart;

/**
 * Closes the bench work: the post repair checklist (complete, or overridden with a reason of a manager), the stock deduction of the fitted
 * parts and the "device ready" message with the balance due and the shop hours.
 */
final class PostRepairHandler
{
    public function __construct(private readonly CustomerNotifier $notifier) {}

    /**
     * @return array{ticket: RepairTicket, notified: bool, failed_points: list<string>}
     *
     * @throws RepairException ticket_not_found, ticket_not_in_repair, checklist_incomplete, insufficient_stock
     */
    public function handle(CompletePostRepairDiagnosticsNotifyCustomerAndWipePasscodeCommand $command): array
    {
        $results = DiagnosticPoints::sanitize($command->results);
        $missing = DiagnosticPoints::missing($results);
        $override = $command->overrideReason === null ? '' : trim($command->overrideReason);

        if ($missing !== [] && $override === '') {
            throw RepairException::because('checklist_incomplete', ['missing' => count($missing)]);
        }

        $ticket = DB::transaction(function () use ($command, $results, $missing, $override): RepairTicket {
            $ticket = RepairTicket::query()->whereKey($command->ticketId)->lockForUpdate()->first() ?? throw RepairException::because('ticket_not_found', [], 404);

            if (! in_array($ticket->status, [TicketStatus::IN_PROGRESS, TicketStatus::IN_MICROSOLDERING, TicketStatus::WAITING_PARTS], true)) {
                throw RepairException::because('ticket_not_in_repair', ['status' => $ticket->status->value]);
            }

            $now = Carbon::now();
            DiagnosticChecklist::query()->updateOrCreate(
                ['ticket_id' => $ticket->id, 'phase' => ChecklistPhase::POST_REPAIR->value],
                [
                    'results' => $results,
                    'battery_health_percent' => $command->batteryHealthPercent,
                    'cosmetic_notes' => $command->cosmeticNotes,
                    'bypassed' => $missing !== [],
                    'bypass_reason' => $missing !== [] ? mb_substr($override, 0, 255) : null,
                    'completed_at' => $now,
                    'completed_by' => $command->actorId,
                ],
            );
            $this->deductStock($ticket);
            $ticket->forceFill(['status' => TicketStatus::READY_FOR_PICKUP->value, 'ready_at' => $now])->save();

            return $ticket;
        });

        $notified = $this->notifier->send($ticket, 'ready', [
            'balance' => $ticket->totalDue(),
            'currency' => $ticket->currency,
            'hours' => (string) config('erepair.store_hours'),
            'link' => $this->notifier->trackingUrl($ticket->tracking_token),
        ]);

        return ['ticket' => $ticket->refresh(), 'notified' => $notified, 'failed_points' => DiagnosticPoints::failed($results)];
    }

    private function deductStock(RepairTicket $ticket): void
    {
        $parts = TicketPart::query()->where('ticket_id', $ticket->id)->where('stock_deducted', false)->where('is_defective', false)->whereNotNull('variant_id')->get();

        foreach ($parts as $part) {
            $variant = PartVariant::query()->whereKey($part->variant_id)->lockForUpdate()->first();

            if ($variant === null) {
                continue;
            }

            if ($variant->stock_quantity < $part->quantity) {
                throw RepairException::because('insufficient_stock', ['sku' => $variant->sku, 'available' => $variant->stock_quantity]);
            }

            $variant->forceFill(['stock_quantity' => $variant->stock_quantity - $part->quantity])->save();
            $part->forceFill(['stock_deducted' => true])->save();
        }
    }
}
