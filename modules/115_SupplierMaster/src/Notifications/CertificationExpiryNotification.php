<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;

/**
 * Tells purchasing and compliance that a certification of a supplier expires in N days, expires today or has expired.
 * Stored as an in-app notification (the texts come from the translation keys of the payload) and mailed.
 */
final class CertificationExpiryNotification extends Notification
{
    use Queueable;

    public const string TitleKey = 'supplier_master.notification.expiryTitle';

    public const string BodyKey = 'supplier_master.notification.expiryBody';

    public function __construct(
        public readonly string $supplierId,
        public readonly string $supplierName,
        public readonly string $documentType,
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
        $replace = ['supplier' => $this->supplierName, 'document' => __("supplier_master.document_type.{$this->documentType}"), 'date' => $this->expiresOn, 'days' => (string) $this->daysLeft];
        $key = $this->daysLeft < 0 ? 'expired' : ($this->daysLeft === 0 ? 'expires_today' : 'expiring');

        return (new MailMessage)
            ->subject(__("supplier_master.notification.{$key}.subject", $replace))
            ->line(__("supplier_master.notification.{$key}.body", $replace));
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return [
            'type' => 'supplier_certification_'.($this->daysLeft < 0 ? 'expired' : ($this->daysLeft === 0 ? 'expires_today' : 'expiring')),
            'title_key' => self::TitleKey,
            'body_key' => self::BodyKey,
            'supplier_id' => $this->supplierId,
            'supplier_name' => $this->supplierName,
            'document_type' => $this->documentType,
            'expires_on' => $this->expiresOn,
            'days_left' => $this->daysLeft,
        ];
    }
}
