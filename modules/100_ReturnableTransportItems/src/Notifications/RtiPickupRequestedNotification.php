<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Notifications;

use Illuminate\Notifications\Notification;

/**
 * Tells logistics that a counterparty asked for an empty pickup on the next truck route. Stored as a database notification: the texts come from the translation
 * keys of the payload (RTI.NOTIFY.*).
 */
final class RtiPickupRequestedNotification extends Notification
{
    public function __construct(
        public readonly string $requestId,
        public readonly string $requestNumber,
        public readonly string $counterpartyName,
        public readonly string $requestedPickupDate,
        public readonly float|int $quantity,
        public readonly string $via,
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
            'title_key' => 'RTI.NOTIFY.TITLE_PICKUP_REQUESTED',
            'body_key' => 'RTI.NOTIFY.BODY_PICKUP_REQUESTED',
            'request_id' => $this->requestId,
            'request_number' => $this->requestNumber,
            'counterparty_name' => $this->counterpartyName,
            'requested_pickup_date' => $this->requestedPickupDate,
            'quantity' => $this->quantity,
            'via' => $this->via,
        ];
    }
}
