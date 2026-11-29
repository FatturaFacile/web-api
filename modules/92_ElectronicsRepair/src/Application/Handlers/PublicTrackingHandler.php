<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Handlers;

use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Domain\Enums\QuoteStatus;
use Modules\ElectronicsRepair\Domain\Exceptions\RepairException;
use Modules\ElectronicsRepair\Models\QuoteUpdate;
use Modules\ElectronicsRepair\Models\RepairTicket;

/**
 * What the customer sees on the public tracking page (reached by the QR code of the receipt) and on the quote approval page. Only what the
 * customer needs: no identifiers of the device, no credentials, no internal notes.
 */
final class PublicTrackingHandler
{
    /**
     * @return array<string, mixed>
     *
     * @throws RepairException ticket_not_found
     */
    public function ticket(string $token): array
    {
        $ticket = RepairTicket::query()->where('tracking_token', $token)->first() ?? throw RepairException::because('ticket_not_found', [], 404);
        $pending = $ticket->quoteUpdates()->where('status', QuoteStatus::PENDING->value)->get()->first(static fn (QuoteUpdate $quote): bool => ! $quote->isExpired());

        return [
            'ticket_number' => $ticket->ticket_number,
            'status' => $ticket->status->value,
            'device' => trim(($ticket->device_brand ?? '').' '.($ticket->device_model ?? '')),
            'intake_at' => $ticket->intake_at?->toIso8601String(),
            'estimated_completion_at' => $ticket->estimated_completion_at?->toIso8601String(),
            'seconds_remaining' => $ticket->estimated_completion_at === null || ! $ticket->status->isOnBench() ? null : (int) Carbon::now()->diffInSeconds($ticket->estimated_completion_at, false),
            'ready_at' => $ticket->ready_at?->toIso8601String(),
            'balance_due' => $ticket->status->isOpen() ? $ticket->totalDue() : null,
            'currency' => $ticket->currency,
            'store_hours' => (string) config('erepair.store_hours'),
            'credentials_wiped' => $ticket->passcode_wiped_at !== null || ! $ticket->hasStoredCredentials(),
            'pending_quote' => $pending === null ? null : $this->quote($pending, $ticket),
        ];
    }

    /**
     * @return array<string, mixed>
     *
     * @throws RepairException quote_not_found
     */
    public function quoteByToken(string $token): array
    {
        $quote = QuoteUpdate::query()->where('approval_token', $token)->first() ?? throw RepairException::because('quote_not_found', [], 404);

        return $this->quote($quote, RepairTicket::query()->findOrFail($quote->ticket_id), $token);
    }

    public function photoPath(string $token): string
    {
        return (string) (QuoteUpdate::query()->where('approval_token', $token)->first() ?? throw RepairException::because('quote_not_found', [], 404))->photo_path;
    }

    /**
     * @return array<string, mixed>
     */
    private function quote(QuoteUpdate $quote, RepairTicket $ticket, ?string $token = null): array
    {
        return [
            'ticket_number' => $ticket->ticket_number,
            'device' => trim(($ticket->device_brand ?? '').' '.($ticket->device_model ?? '')),
            'finding' => $quote->finding,
            'quote_delta' => $quote->quote_delta,
            'currency' => $ticket->currency,
            'status' => $quote->status->value,
            'expired' => $quote->isExpired(),
            'expires_at' => $quote->expires_at?->toIso8601String(),
            'responded_at' => $quote->responded_at?->toIso8601String(),
            'token' => $token,
        ];
    }
}
