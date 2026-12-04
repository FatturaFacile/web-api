<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Broadcast;

use Illuminate\Contracts\Events\Dispatcher;
use Modules\Platform\Localization\Customizer\Domain\Events\TenantTranslationUpdatedDomainEvent;

/**
 * Turns the domain event into the WebSocket event of the tenant channel. A broadcasting failure never fails the save: the clients
 * revalidate their bundle by ETag on the next load anyway.
 */
final class BroadcastTenantTranslationUpdate
{
    public function __construct(private readonly Dispatcher $events) {}

    public function handle(TenantTranslationUpdatedDomainEvent $event): void
    {
        try {
            $this->events->dispatch(new TenantTranslationsBroadcast($event->tenantId, $event->localeCodes, $event->updatedKeys, $event->versionHashes, $event->etags));
        } catch (\Throwable $exception) {
            report($exception);
        }
    }
}
