<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Gateways;

use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\WorkshopTireShop\Domain\Contracts\WorkOrderInvoiceGateway;

/**
 * Invoices of the work orders are created by the invoicing engine, the same writer the other verticals use (numbering, VAT, fiscal rules, ledger).
 */
final readonly class InvoicingEngineGateway implements WorkOrderInvoiceGateway
{
    public function __construct(private InvoicingServiceInterface $invoicing)
    {
    }

    public function createInvoice(array $header, array $items): array
    {
        $invoice = $this->invoicing->createInvoice($header + ['skip_environmental_lines' => true], $items);

        return ['id' => (string) $invoice->id, 'number' => $invoice->invoice_number !== null ? (string) $invoice->invoice_number : null];
    }
}
