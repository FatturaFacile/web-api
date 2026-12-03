<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\AnonymousNotifiable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;
use Modules\IndustrialEam\Application\Services\EamDictionary;

/**
 * Priority dispatch of a breakdown reported at the line: the maintenance team gets a database notification, an external vendor a mail. The texts come from the
 * translation keys of the payload (EAM.NOTIFY.*).
 */
final class BreakdownDispatchedNotification extends Notification
{
    use Queueable;

    public function __construct(
        public readonly string $workOrderId,
        public readonly string $workOrderNumber,
        public readonly string $assetCode,
        public readonly string $assetName,
        public readonly string $priority,
        public readonly string $description,
    ) {}

    /**
     * @return list<string>
     */
    public function via(object $notifiable): array
    {
        return $notifiable instanceof AnonymousNotifiable ? ['mail'] : ['database'];
    }

    public function toMail(object $notifiable): MailMessage
    {
        $dictionary = app(EamDictionary::class);
        $locale = app()->getLocale();
        $replace = ['number' => $this->workOrderNumber, 'asset' => $this->assetCode.' '.$this->assetName];

        return (new MailMessage)
            ->subject($dictionary->text($locale, 'EAM.NOTIFY.TITLE_BREAKDOWN', $replace))
            ->line($dictionary->text($locale, 'EAM.NOTIFY.BODY_BREAKDOWN', $replace))
            ->line($this->description);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return [
            'title_key' => 'EAM.NOTIFY.TITLE_BREAKDOWN',
            'body_key' => 'EAM.NOTIFY.BODY_BREAKDOWN',
            'work_order_id' => $this->workOrderId,
            'work_order_number' => $this->workOrderNumber,
            'asset_code' => $this->assetCode,
            'asset_name' => $this->assetName,
            'priority' => $this->priority,
            'description' => $this->description,
        ];
    }
}
