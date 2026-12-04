<?php

declare(strict_types=1);

namespace Modules\Inventory\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;

/**
 * Digest sent to the warehouse managers when lots reach a new shelf-life alert stage (yellow, removal date, red).
 */
final class LotExpiryAlertNotification extends Notification
{
    use Queueable;

    /**
     * @param  list<array{lot_id: string, lot_number: string, item: string, stage: string, remaining_days: int, governing_date: string}>  $entries
     */
    public function __construct(public readonly array $entries) {}

    /**
     * @return list<string>
     */
    public function via(object $notifiable): array
    {
        return ['database', 'mail'];
    }

    public function toMail(object $notifiable): MailMessage
    {
        $mail = (new MailMessage)
            ->subject(__('shelf_life.alert.subject', ['count' => count($this->entries)]))
            ->greeting(__('shelf_life.alert.greeting'))
            ->line(__('shelf_life.alert.intro', ['count' => count($this->entries)]));

        foreach ($this->entries as $entry) {
            $mail->line(__('shelf_life.alert.line', [
                'lot' => $entry['lot_number'],
                'item' => $entry['item'],
                'stage' => __('shelf_life.alert.stage.'.$entry['stage']),
                'days' => $entry['remaining_days'],
                'date' => $entry['governing_date'],
            ]));
        }

        return $mail->action(__('shelf_life.alert.action'), rtrim((string) config('app.frontend_url', config('app.url')), '/').'/inventory/shelf-life');
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return [
            'type' => 'inventory.shelf_life_alert',
            'title' => __('shelf_life.alert.subject', ['count' => count($this->entries)]),
            'entries' => $this->entries,
        ];
    }
}
