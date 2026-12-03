<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;

/**
 * Tells the supplier that the buyer approved or rejected its change proposal. Sent by mail to the supplier contact (the
 * supplier has no user of the company to store a database notification for), in the language of the supplier.
 */
final class OrderChangeDecidedNotification extends Notification
{
    use Queueable;

    public function __construct(
        public readonly string $proposalId,
        public readonly string $orderNumber,
        public readonly bool $approved,
        public readonly ?string $reason = null,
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
        $key = $this->approved ? 'approved' : 'rejected';
        $replace = ['order' => $this->orderNumber, 'reason' => (string) $this->reason];
        $message = (new MailMessage)
            ->subject(__("supplier_orders.notification.proposal_decided.{$key}.subject", $replace))
            ->line(__("supplier_orders.notification.proposal_decided.{$key}.body", $replace));

        if (! $this->approved && filled($this->reason)) {
            $message->line(__('supplier_orders.notification.proposal_decided.reason', $replace));
        }

        return $message;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return [
            'type' => 'supplier_order_change_'.($this->approved ? 'approved' : 'rejected'),
            'proposal_id' => $this->proposalId,
            'order' => $this->orderNumber,
        ];
    }
}
