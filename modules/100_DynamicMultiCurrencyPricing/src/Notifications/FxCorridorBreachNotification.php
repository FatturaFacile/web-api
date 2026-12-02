<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;

/**
 * Tells the commercial managers and directors that a currency price list stayed outside its FX corridor for the threshold of consecutive days and
 * that a guided repricing proposal waits for them. Stored for the in-app bell and mailed when the user has an address.
 */
final class FxCorridorBreachNotification extends Notification
{
    use Queueable;

    /**
     * @param  array<string, string>  $replace  `code`, `pair`, `reference`, `spot`, `deviation`, `days`
     */
    public function __construct(
        public readonly string $priceListId,
        public readonly string $proposalId,
        public readonly array $replace,
    ) {
        $this->afterCommit();
    }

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
            ->subject(__('fx_pricing.notifications.breach.subject', $this->replace))
            ->line(__('fx_pricing.notifications.breach.body', $this->replace))
            ->line(__('fx_pricing.notifications.breach.action'));
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return [
            'kind' => 'fx_pricing_corridor_breach',
            'price_list_id' => $this->priceListId,
            'proposal_id' => $this->proposalId,
            'title' => __('fx_pricing.notifications.breach.subject', $this->replace),
            'message' => __('fx_pricing.notifications.breach.body', $this->replace),
        ] + $this->replace;
    }
}
