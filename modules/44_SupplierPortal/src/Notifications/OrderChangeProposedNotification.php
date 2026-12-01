<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;

/**
 * Tells the buyer that a supplier proposed changes to a purchase order. Stored as a database notification (translation
 * keys and parameters, so the client renders it in the language of the reader) and mailed in the language of the recipient.
 */
final class OrderChangeProposedNotification extends Notification
{
    use Queueable;

    public function __construct(
        public readonly string $proposalId,
        public readonly string $purchaseOrderId,
        public readonly string $orderNumber,
        public readonly string $supplierName,
        public readonly int $linesCount,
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
        $replace = ['order' => $this->orderNumber, 'supplier' => $this->supplierName, 'lines' => (string) $this->linesCount];

        return (new MailMessage)
            ->subject(__('supplier_orders.notification.proposal_submitted.subject', $replace))
            ->line(__('supplier_orders.notification.proposal_submitted.body', $replace));
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return [
            'type' => 'supplier_order_change_proposed',
            'title_key' => 'SUPPLIER_ORDERS.NOTIFICATION.PROPOSAL_SUBMITTED_TITLE',
            'message_key' => 'SUPPLIER_ORDERS.NOTIFICATION.PROPOSAL_SUBMITTED_BODY',
            'params' => ['order' => $this->orderNumber, 'supplier' => $this->supplierName, 'lines' => $this->linesCount],
            'proposal_id' => $this->proposalId,
            'purchase_order_id' => $this->purchaseOrderId,
        ];
    }
}
