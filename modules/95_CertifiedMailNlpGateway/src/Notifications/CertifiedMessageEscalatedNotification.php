<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;

/**
 * Anti-forfeiture alert: an act that carries (or may carry) a peremptory term has not been taken in charge. Stored for the in-app bell and mailed when the
 * user has an address.
 */
final class CertifiedMessageEscalatedNotification extends Notification
{
    use Queueable;

    public function __construct(public readonly CertifiedMessage $message, public readonly int $level) {}

    /**
     * @return list<string>
     */
    public function via(object $notifiable): array
    {
        return filled($notifiable->email ?? null) ? ['database', 'mail'] : ['database'];
    }

    public function toMail(object $notifiable): MailMessage
    {
        $replace = $this->replacements();

        return (new MailMessage)
            ->subject(__('certified_mail.escalation.subject', $replace))
            ->line(__('certified_mail.escalation.body', $replace));
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return [
            'kind' => 'certified_mail_escalation',
            'message_id' => (string) $this->message->getKey(),
            'subject' => (string) $this->message->subject,
            'act_category' => $this->message->act_category->value,
            'urgency_level' => $this->message->urgency_level?->value,
            'next_due_at' => $this->message->next_due_at?->toIso8601String(),
            'level' => $this->level,
        ];
    }

    /**
     * @return array<string, string>
     */
    private function replacements(): array
    {
        return [
            'subject' => (string) $this->message->subject,
            'due' => $this->message->next_due_at?->format('d/m/Y') ?? '-',
            'hours' => (string) ($this->level * (int) config('certified_mail.escalation_after_hours', 24)),
        ];
    }
}
