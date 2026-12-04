<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Notifications;

use Carbon\CarbonInterface;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;

/**
 * E-mail with the custody statement (PDF) and the link to the self-service portal. The texts come from the translation keys RTI.STATEMENT.MAIL_*.
 */
final class RtiCustodyStatementNotification extends Notification
{
    /**
     * @param  array<string, string>  $phrases
     */
    public function __construct(
        public readonly string $language,
        public readonly string $counterpartyName,
        public readonly string $portalUrl,
        public readonly CarbonInterface $expiresAt,
        public readonly string $pdf,
        public readonly string $filename,
        public readonly array $phrases,
    ) {}

    /**
     * @return list<string>
     */
    public function via(object $notifiable): array
    {
        return ['mail'];
    }

    public function toMail(object $notifiable): MailMessage
    {
        $text = fn (string $key, array $replace = []): string => str_replace(array_map(static fn (string $name): string => '{'.$name.'}', array_keys($replace)), array_values($replace), $this->phrases[$key] ?? 'RTI.STATEMENT.'.$key);

        return (new MailMessage)
            ->subject($text('MAIL_SUBJECT'))
            ->greeting($text('MAIL_GREETING', ['name' => $this->counterpartyName]))
            ->line($text('MAIL_BODY'))
            ->action($text('MAIL_ACTION'), $this->portalUrl)
            ->line($text('MAIL_EXPIRES', ['date' => $this->expiresAt->toDateString()]))
            ->attachData($this->pdf, $this->filename, ['mime' => 'application/pdf']);
    }
}
