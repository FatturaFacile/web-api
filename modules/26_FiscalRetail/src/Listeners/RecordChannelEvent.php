<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Listeners;

use Modules\FiscalRetail\Contracts\ChannelEvent;
use Modules\FiscalRetail\Models\RetailChannelEvent;

/**
 * Keeps every channel event in the feed read by the shops and the tills.
 */
final class RecordChannelEvent
{
    public function handle(ChannelEvent $event): void
    {
        RetailChannelEvent::query()->create([
            'tenant_id' => $event->tenantId(),
            'type' => $event->type(),
            'channel' => $event->channel(),
            'payload' => $event->payload(),
            'occurred_at' => now(),
        ]);
    }
}
