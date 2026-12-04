<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\AnonymousNotifiable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;

/**
 * Tells the supplier (its portal users, or its contact when it has none) that one of its documents is about to expire,
 * expires today or has expired, and what to do. In-app for portal users, by email for everybody; the language is the one
 * of the recipient.
 */
final class SupplierDocumentExpiryPortalNotification extends Notification
{
    use Queueable;

    public function __construct(
        public readonly string $companyName,
        public readonly string $documentName,
        public readonly string $expiresOn,
        public readonly int $daysLeft,
        public readonly bool $isBlocking,
        public readonly string $requirementId,
        public readonly string $requirementCode = '',
    ) {}

    /**
     * @return list<string>
     */
    public function via(object $notifiable): array
    {
        return $notifiable instanceof AnonymousNotifiable ? ['mail'] : ['database', 'mail'];
    }

    public function toMail(object $notifiable): MailMessage
    {
        $message = (new MailMessage)
            ->subject(__("supplier_qualification.portal_notification.{$this->kind()}.subject", $this->replacements()))
            ->line(__("supplier_qualification.portal_notification.{$this->kind()}.body", $this->replacements()));

        if ($this->isBlocking) {
            $message->line(__('supplier_qualification.portal_notification.blocking_line'));
        }

        return $message->line(__('supplier_qualification.portal_notification.action_line'));
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return [
            'type' => 'supplier_document_'.($this->daysLeft < 0 ? 'expired' : 'expiring'),
            'message_key' => 'SUPPLIER_QUALIFICATION.PORTAL_NOTIFICATION.'.strtoupper($this->kind()),
            'requirement_id' => $this->requirementId,
            'document' => $this->documentName,
            'expires_on' => $this->expiresOn,
            'days_left' => $this->daysLeft,
            'is_blocking' => $this->isBlocking,
            'params' => $this->replacements(),
        ];
    }

    private function kind(): string
    {
        return match (true) {
            $this->daysLeft < 0 => 'expired',
            $this->daysLeft === 0 => 'expiry_day',
            default => 'expiring',
        };
    }

    /**
     * @return array<string, string>
     */
    private function replacements(): array
    {
        $key = 'supplier_qualification.documents.'.$this->requirementCode;
        $document = $this->requirementCode !== '' && __($key) !== $key ? __($key) : $this->documentName;

        return ['company' => $this->companyName, 'document' => $document, 'date' => $this->expiresOn, 'days' => (string) $this->daysLeft];
    }
}
