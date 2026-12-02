<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;

/**
 * Tells the buyer and the warehouse that a supplier announced a shipment (advance shipping notice).
 */
final class AsnSubmittedNotification extends Notification
{
    use Queueable;

    public function __construct(
        public readonly string $asnId,
        public readonly string $asnNumber,
        public readonly string $orderNumber,
        public readonly string $supplierName,
        public readonly string $ddtNumber,
        public readonly ?string $expectedArrival,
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
        $replace = ['asn' => $this->asnNumber, 'order' => $this->orderNumber, 'supplier' => $this->supplierName, 'ddt' => $this->ddtNumber, 'date' => (string) $this->expectedArrival];

        return (new MailMessage)
            ->subject(__('supplier_orders.notification.asn_submitted.subject', $replace))
            ->line(__('supplier_orders.notification.asn_submitted.body', $replace));
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return [
            'type' => 'supplier_asn_submitted',
            'title_key' => 'SUPPLIER_ORDERS.NOTIFICATION.ASN_SUBMITTED_TITLE',
            'message_key' => 'SUPPLIER_ORDERS.NOTIFICATION.ASN_SUBMITTED_BODY',
            'params' => ['asn' => $this->asnNumber, 'order' => $this->orderNumber, 'supplier' => $this->supplierName, 'ddt' => $this->ddtNumber, 'date' => $this->expectedArrival],
            'asn_id' => $this->asnId,
        ];
    }
}
