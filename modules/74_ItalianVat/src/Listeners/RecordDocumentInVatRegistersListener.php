<?php

declare(strict_types=1);

namespace Modules\ItalianVat\Listeners;

use Modules\GeneralLedger\Events\PassiveInvoicePostedEvent;
use Modules\Invoicing\Events\InvoicePostedEvent;
use Modules\ItalianVat\Services\VatRegisterBridgeService;
use Throwable;

/**
 * Records an issued sales invoice and a received supplier invoice in the Italian VAT registers when they are posted.
 * Idempotent (see VatRegisterBridgeService); a failure is reported and never fails the posting of the document, the
 * registers can be completed later from the bridge endpoint.
 */
final readonly class RecordDocumentInVatRegistersListener
{
    public function __construct(private VatRegisterBridgeService $bridge) {}

    public function handleSales(InvoicePostedEvent $event): void
    {
        try {
            $this->bridge->recordSalesInvoice($event->tenantId, $event->invoiceId);
        } catch (Throwable $exception) {
            report($exception);
        }
    }

    public function handlePurchase(PassiveInvoicePostedEvent $event): void
    {
        try {
            $this->bridge->recordPassiveInvoice($event->tenantId, $event->invoiceId);
        } catch (Throwable $exception) {
            report($exception);
        }
    }
}
