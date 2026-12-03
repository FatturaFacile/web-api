<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;

/**
 * Alert of the MSP operations to the responsible staff: low prepaid-hours balance, renewal quote opened, hardware warranty or software maintenance about to
 * expire, seat change asked by a customer. Stored as a database notification and mailed; the texts come from lang msp_operations.alerts.<type>.
 */
final class MspAlertNotification extends Notification
{
    use Queueable;

    public const string LowBalance = 'low_balance';

    public const string RenewalProposed = 'renewal_proposed';

    public const string AssetExpiring = 'asset_expiring';

    public const string SeatRequested = 'seat_requested';

    public const string SeatDecided = 'seat_decided';

    /**
     * @param  array<string, scalar|null>  $params  placeholders of the texts
     * @param  array<string, mixed>  $context  ids for the record (contract, asset, subscription)
     */
    public function __construct(public readonly string $type, public readonly array $params = [], public readonly array $context = []) {}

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
            ->subject($this->subject())
            ->line($this->body());
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return ['module' => 'msp', 'type' => $this->type, 'title' => $this->subject(), 'body' => $this->body(), 'context' => $this->context];
    }

    private function subject(): string
    {
        return (string) __('msp_operations.alerts.'.$this->type.'.subject', $this->params);
    }

    private function body(): string
    {
        return (string) __('msp_operations.alerts.'.$this->type.'.body', $this->params);
    }
}
