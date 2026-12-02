<?php

declare(strict_types=1);

namespace Modules\Cmms\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Notification;

/**
 * Tells the maintenance and purchasing managers that a spare part fell under its reorder point and a reorder request waits for approval. Stored as a database
 * notification: the texts come from the translation keys of the payload (CMMS.NOTIFY.*).
 */
final class SparePartReorderNotification extends Notification
{
    use Queueable;

    public function __construct(
        public readonly string $requestId,
        public readonly string $requestNumber,
        public readonly string $productName,
        public readonly string $productSku,
        public readonly float $quantity,
        public readonly float $onHand,
        public readonly string $trigger,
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
            'title_key' => 'CMMS.NOTIFY.TITLE_REORDER',
            'body_key' => 'CMMS.NOTIFY.BODY_REORDER',
            'request_id' => $this->requestId,
            'request_number' => $this->requestNumber,
            'product_name' => $this->productName,
            'product_sku' => $this->productSku,
            'quantity' => $this->quantity,
            'on_hand' => $this->onHand,
            'trigger' => $this->trigger,
        ];
    }
}
