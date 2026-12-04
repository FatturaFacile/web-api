<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Listeners;

use Illuminate\Support\Facades\Log;
use Modules\DangerousGoods\Application\Services\ReachOpchimSdsDispatchService;
use Modules\Invoicing\Events\DeliveryNoteIssuedEvent;
use Throwable;

/**
 * First supply on a delivery note: the customer gets the active safety data sheet of every dangerous product it never received. A failure never stops the
 * delivery note, the ledger row (or the log) carries it.
 */
final readonly class SendSdsOnDeliveryNoteIssuedListener
{
    public function __construct(private ReachOpchimSdsDispatchService $dispatcher) {}

    public function handle(DeliveryNoteIssuedEvent $event): void
    {
        try {
            $this->dispatcher->dispatchForDeliveryNote($event->deliveryNoteId);
        } catch (Throwable $e) {
            Log::error('Safety data sheet dispatch of a delivery note failed.', ['delivery_note_id' => $event->deliveryNoteId, 'reason' => $e->getMessage()]);
        }
    }
}
