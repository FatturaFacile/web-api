<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;

/**
 * Tells the purchasing staff that the vendor rating of a supplier fell to tier C (conditional) or BLOCKED. Stored as a
 * database notification and mailed.
 */
final class VendorRatingTierDowngradedNotification extends Notification
{
    use Queueable;

    public function __construct(
        public readonly string $supplierName,
        public readonly string $supplierId,
        public readonly ?string $previousTier,
        public readonly string $tier,
        public readonly ?string $score,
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
        $replace = ['supplier' => $this->supplierName, 'tier' => $this->tier, 'previous' => $this->previousTier ?? '-', 'score' => $this->score ?? '-'];

        return (new MailMessage)
            ->subject(__('vendor_rating.notification.downgraded.subject', $replace))
            ->line(__('vendor_rating.notification.downgraded.body', $replace));
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return [
            'type' => 'vendor_rating_downgraded',
            'supplier_id' => $this->supplierId,
            'supplier_name' => $this->supplierName,
            'previous_tier' => $this->previousTier,
            'tier' => $this->tier,
            'score' => $this->score,
        ];
    }
}
