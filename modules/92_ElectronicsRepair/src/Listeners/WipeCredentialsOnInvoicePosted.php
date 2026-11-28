<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Listeners;

use Modules\ElectronicsRepair\Application\Handlers\DeliveryHandler;
use Modules\Invoicing\Events\InvoicePostedEvent;

/**
 * The invoice of a repair is issued: the unlock credentials of the tickets linked to it (and asking for the automatic wipe) are wiped now,
 * without waiting for the pickup (GDPR / nLPD: the credentials never outlive the work they were given for).
 */
final class WipeCredentialsOnInvoicePosted
{
    public function __construct(private readonly DeliveryHandler $handler) {}

    public function handle(InvoicePostedEvent $event): void
    {
        $this->handler->wipeForInvoice($event->invoiceId);
    }
}
