<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Services;

use Illuminate\Support\Facades\Log;
use Modules\Communication\DTOs\DeliveryMessage;
use Modules\Communication\Services\MessageDispatcher;
use Modules\ElectronicsRepair\Domain\Enums\NotifyChannel;
use Modules\ElectronicsRepair\Models\RepairTicket;
use Throwable;

/**
 * Sends the messages of a repair ticket (quote approval link, device ready, unclaimed reminders) through the Communication module, on the
 * SMS, WhatsApp or e-mail channel configured by the shop, in the language of the customer. A failed delivery never breaks the repair flow:
 * it is logged and reported to the caller.
 */
final class CustomerNotifier
{
    public function __construct(private readonly MessageDispatcher $dispatcher) {}

    /**
     * @param  array<string, scalar|null>  $replace
     */
    public function send(RepairTicket $ticket, string $template, array $replace, ?NotifyChannel $channel = null): bool
    {
        $channel ??= $ticket->notify_channel;
        $recipient = $channel === NotifyChannel::EMAIL ? $ticket->customer_email : $ticket->customer_phone;

        if ($recipient === null || $recipient === '') {
            return false;
        }

        $locale = in_array($ticket->customer_locale, ['it', 'de', 'fr', 'en'], true) ? $ticket->customer_locale : 'it';
        $replace += ['ticket' => $ticket->ticket_number, 'device' => trim(($ticket->device_brand ?? '').' '.($ticket->device_model ?? '')), 'name' => $ticket->customer_name];
        $body = (string) __('erepair.notify.'.$template.'.body', array_map('strval', $replace), $locale);
        $subject = (string) __('erepair.notify.'.$template.'.subject', array_map('strval', $replace), $locale);

        try {
            $log = $this->dispatcher->dispatch(
                $channel->value,
                new DeliveryMessage($channel->value, $recipient, $subject, $body),
                ['tenant_id' => $ticket->tenant_id, 'document_type' => 'erepair_ticket', 'document_id' => $ticket->getKey(), 'message_type' => 'notification', 'locale' => $locale],
                $this->dispatcher->settings($channel->value),
            );

            return $log->status !== 'failed';
        } catch (Throwable $exception) {
            Log::warning('Repair notification failed', ['ticket' => $ticket->getKey(), 'template' => $template, 'error' => $exception->getMessage()]);

            return false;
        }
    }

    public function trackingUrl(string $token): string
    {
        return rtrim((string) config('app.frontend_url', config('app.url')), '/').str_replace('{token}', $token, (string) config('erepair.tracking_path'));
    }
}
