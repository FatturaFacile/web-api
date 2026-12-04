<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Services;

use Illuminate\Contracts\Events\Dispatcher;
use Modules\FiscalRetail\Contracts\ChannelEvent;

/**
 * Publishes a channel event on the application event bus; the recorder listener keeps it in the feed.
 */
final class ChannelEventPublisher
{
    public function __construct(private readonly Dispatcher $events) {}

    public function publish(ChannelEvent $event): void
    {
        $this->events->dispatch($event);
    }
}
