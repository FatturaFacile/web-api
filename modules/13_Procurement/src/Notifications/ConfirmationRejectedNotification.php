<?php

declare(strict_types=1);

namespace Modules\Procurement\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Notification;

/**
 * Tells the buyer that the confirmation of the supplier was rejected: the order keeps its dates and prices. Stored as a
 * database notification: the texts come from the translation keys of the payload.
 */
final class ConfirmationRejectedNotification extends Notification
{
    use Queueable;

    public const string TitleKey = 'procurement.confirmationReview.notification.rejectedTitle';

    public const string BodyKey = 'procurement.confirmationReview.notification.rejectedBody';

    public function __construct(
        public readonly string $purchaseOrderId,
        public readonly string $poNumber,
        public readonly string $confirmationId,
        public readonly string $confirmationNumber,
        public readonly string $reason,
    ) {}

    /**
     * @return list<string>
     */
    public function via(object $notifiable): array
    {
        return ['database'];
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return [
            'title_key' => self::TitleKey,
            'body_key' => self::BodyKey,
            'purchase_order_id' => $this->purchaseOrderId,
            'po_number' => $this->poNumber,
            'confirmation_id' => $this->confirmationId,
            'confirmation_number' => $this->confirmationNumber,
            'reason' => $this->reason,
        ];
    }
}
