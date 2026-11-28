<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Handlers;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\ElectronicsRepair\Application\Commands\SendMicroscopeQuoteApprovalCommand;
use Modules\ElectronicsRepair\Application\Services\CustomerNotifier;
use Modules\ElectronicsRepair\Domain\Enums\NotifyChannel;
use Modules\ElectronicsRepair\Domain\Enums\QuoteStatus;
use Modules\ElectronicsRepair\Domain\Enums\TicketStatus;
use Modules\ElectronicsRepair\Domain\Exceptions\RepairException;
use Modules\ElectronicsRepair\Models\QuoteUpdate;
use Modules\ElectronicsRepair\Models\RepairTicket;

/**
 * Microscope quote updates: the technician attaches a photo and the extra cost, the customer approves or rejects with one click on a public
 * link. Only one answer is accepted per link and only before it expires.
 */
final class QuoteHandler
{
    public function __construct(private readonly CustomerNotifier $notifier) {}

    /**
     * @throws RepairException ticket_not_found, ticket_not_on_bench, quote_already_pending
     */
    public function send(SendMicroscopeQuoteApprovalCommand $command): QuoteUpdate
    {
        $path = $command->photo->store('erepair/quotes', 'local');

        try {
            [$quote, $ticket] = DB::transaction(function () use ($command, $path): array {
                $ticket = RepairTicket::query()->whereKey($command->ticketId)->lockForUpdate()->first() ?? throw RepairException::because('ticket_not_found', [], 404);

                if (! $ticket->status->isOnBench()) {
                    throw RepairException::because('ticket_not_on_bench', ['status' => $ticket->status->value]);
                }

                if ($ticket->quoteUpdates()->where('status', QuoteStatus::PENDING->value)->exists()) {
                    throw RepairException::because('quote_already_pending');
                }

                $quote = QuoteUpdate::query()->create([
                    'ticket_id' => $ticket->id,
                    'photo_path' => (string) $path,
                    'finding' => $command->finding,
                    'quote_delta' => $command->quoteDelta,
                    'approval_token' => Str::random(48),
                    'status' => QuoteStatus::PENDING->value,
                    'expires_at' => Carbon::now()->addDays((int) config('erepair.quote_link_days', 7)),
                ]);
                $ticket->forceFill(['status' => TicketStatus::WAITING_QUOTE_APPROVAL->value])->save();

                return [$quote, $ticket];
            });
        } catch (RepairException $exception) {
            Storage::disk('local')->delete((string) $path);

            throw $exception;
        }

        $channel = NotifyChannel::tryFrom((string) $command->channel) ?? $ticket->notify_channel;
        $sent = $this->notifier->send($ticket, 'quote', [
            'amount' => number_format($command->quoteDelta, 2, '.', ''),
            'currency' => $ticket->currency,
            'finding' => (string) $command->finding,
            'link' => $this->notifier->trackingUrl($ticket->tracking_token).'?quote='.$quote->approval_token,
        ], $channel);

        if ($sent) {
            $quote->forceFill(['sent_at' => Carbon::now(), 'sent_channel' => $channel->value])->save();
        }

        return $quote->refresh();
    }

    /**
     * Customer answer on the public page.
     *
     * @throws RepairException quote_not_found, quote_already_answered, quote_expired
     */
    public function respond(string $token, bool $approve, ?string $ip): QuoteUpdate
    {
        return DB::transaction(function () use ($token, $approve, $ip): QuoteUpdate {
            $quote = QuoteUpdate::query()->where('approval_token', $token)->lockForUpdate()->first() ?? throw RepairException::because('quote_not_found', [], 404);

            if ($quote->status !== QuoteStatus::PENDING) {
                throw RepairException::because('quote_already_answered', [], 409);
            }

            if ($quote->isExpired()) {
                throw RepairException::because('quote_expired', [], 410);
            }

            $ticket = RepairTicket::query()->whereKey($quote->ticket_id)->lockForUpdate()->firstOrFail();
            $quote->forceFill([
                'status' => ($approve ? QuoteStatus::APPROVED : QuoteStatus::REJECTED)->value,
                'responded_at' => Carbon::now(),
                'responded_ip' => $ip,
            ])->save();

            if ($approve) {
                $ticket->extra_quote_amount = number_format((float) $ticket->extra_quote_amount + (float) $quote->quote_delta, 2, '.', '');
            }

            if ($ticket->status === TicketStatus::WAITING_QUOTE_APPROVAL) {
                $ticket->status = TicketStatus::IN_PROGRESS;
            }

            $ticket->save();

            return $quote;
        });
    }
}
