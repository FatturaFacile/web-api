<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Listeners;

use Modules\DangerousGoods\Application\Services\AdrComplianceService;
use Modules\Invoicing\Events\DeliveryNoteDispatching;

/**
 * Stops the dispatch of a delivery note that loads together goods the ADR forbids to mix (ADR 7.5.2): the dispatch fails with a 422 problem.
 */
final readonly class GuardDeliveryNoteDispatchListener
{
    public function __construct(private AdrComplianceService $compliance) {}

    public function handle(DeliveryNoteDispatching $event): void
    {
        $this->compliance->guardDispatch($event->deliveryNote);
    }
}
