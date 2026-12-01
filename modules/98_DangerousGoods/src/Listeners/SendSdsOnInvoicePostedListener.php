<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Listeners;

use Illuminate\Support\Facades\Log;
use Modules\DangerousGoods\Application\Services\ReachOpchimSdsDispatchService;
use Modules\Invoicing\Events\InvoicePostedEvent;
use Throwable;

/**
 * First supply on an invoice: the customer gets the active safety data sheet of every dangerous product it never received. A failure never stops the
 * invoice, the ledger row (or the log) carries it.
 */
final readonly class SendSdsOnInvoicePostedListener
{
    public function __construct(private ReachOpchimSdsDispatchService $dispatcher) {}

    public function handle(InvoicePostedEvent $event): void
    {
        try {
            $this->dispatcher->dispatchForInvoice($event->invoiceId);
        } catch (Throwable $e) {
            Log::error('Safety data sheet dispatch of an invoice failed.', ['invoice_id' => $event->invoiceId, 'reason' => $e->getMessage()]);
        }
    }
}
