<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;

/**
 * Tells the purchasing staff that a proof of origin of a supplier (EUR.1, REX declaration, approved exporter authorisation)
 * is about to expire or has expired: from then on the preferential duty no longer counts in the landed cost comparison.
 * Text comes from lang/<locale>/supplier_catalog.php (notification.origin_*).
 */
final class OriginDocumentExpiringNotification extends Notification
{
    use Queueable;

    public function __construct(
        public readonly string $documentId,
        public readonly string $documentType,
        public readonly string $number,
        public readonly string $supplierId,
        public readonly string $expiresOn,
        public readonly int $daysLeft,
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
        return (new MailMessage)
            ->subject(__("supplier_catalog.notification.origin_{$this->kind()}.subject", $this->replacements()))
            ->line(__("supplier_catalog.notification.origin_{$this->kind()}.body", $this->replacements()));
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return [
            'type' => 'supplier_origin_document_'.($this->daysLeft < 0 ? 'expired' : 'expiring'),
            'message_key' => 'SUPPLIER_CATALOG.NOTIFICATION.ORIGIN_'.strtoupper($this->kind()),
            'document_id' => $this->documentId,
            'document_type' => $this->documentType,
            'number' => $this->number,
            'supplier_id' => $this->supplierId,
            'expires_on' => $this->expiresOn,
            'days_left' => $this->daysLeft,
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
        return [
            'type' => __('supplier_catalog.origin_document_types.'.$this->documentType),
            'number' => $this->number,
            'date' => $this->expiresOn,
            'days' => (string) $this->daysLeft,
        ];
    }
}
