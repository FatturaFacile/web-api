<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Notification;

/**
 * A critical MRO spare part fell to or under its minimum stock (after a reservation for a preventive work order or a consumption).
 */
final class CriticalSpareLowStockNotification extends Notification
{
    use Queueable;

    public function __construct(
        public readonly string $assetCode,
        public readonly string $itemName,
        public readonly string $itemSku,
        public readonly float $available,
        public readonly float $minimum,
        public readonly float $reorderQuantity,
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
            'title_key' => 'EAM.NOTIFY.TITLE_LOW_STOCK',
            'body_key' => 'EAM.NOTIFY.BODY_LOW_STOCK',
            'asset_code' => $this->assetCode,
            'item_name' => $this->itemName,
            'item_sku' => $this->itemSku,
            'available' => $this->available,
            'minimum' => $this->minimum,
            'reorder_quantity' => $this->reorderQuantity,
        ];
    }
}
