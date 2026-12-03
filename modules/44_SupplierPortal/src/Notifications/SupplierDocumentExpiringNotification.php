<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;

/**
 * Tells the purchasing and quality staff that a document of a supplier is about to expire, expires today or has expired.
 * Stored as a database notification and mailed, in the language of the recipient (the sender sets the locale of the
 * notification). Text comes from lang/<locale>/supplier_qualification.php; the database record carries a translation key
 * and its parameters so the in-app list renders it in the language of the screen.
 */
final class SupplierDocumentExpiringNotification extends Notification
{
    use Queueable;

    public function __construct(
        public readonly string $supplierName,
        public readonly string $documentName,
        public readonly string $expiresOn,
        public readonly int $daysLeft,
        public readonly string $supplierId,
        public readonly bool $isBlocking = false,
        public readonly string $requirementCode = '',
    ) {}

    /**
     * @return list<string>
     */
    public function via(object $notifiable): array
    {
        return filled($notifiable->email ?? null) ? ['database', 'mail'] : ['database'];
    }

    public function toMail(object $notifiable): MailMessage
    {
        $message = (new MailMessage)
            ->subject(__("supplier_qualification.notification.{$this->kind()}.subject", $this->replacements()))
            ->line(__("supplier_qualification.notification.{$this->kind()}.body", $this->replacements()));

        if ($this->isBlocking) {
            $message->line(__('supplier_qualification.notification.blocking_line'));
        }

        return $message;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return [
            'type' => 'supplier_document_'.($this->daysLeft < 0 ? 'expired' : 'expiring'),
            'message_key' => 'SUPPLIER_QUALIFICATION.NOTIFICATION.'.strtoupper($this->kind()),
            'supplier_id' => $this->supplierId,
            'supplier_name' => $this->supplierName,
            'document' => $this->documentName,
            'requirement_code' => $this->requirementCode,
            'expires_on' => $this->expiresOn,
            'days_left' => $this->daysLeft,
            'is_blocking' => $this->isBlocking,
            'params' => $this->replacements(),
        ];
    }

    /**
     * expiring (in some days), expiry_day (today) or expired.
     */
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

        return ['supplier' => $this->supplierName, 'document' => $document, 'date' => $this->expiresOn, 'days' => (string) $this->daysLeft];
    }
}
