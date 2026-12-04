<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Commands;

/**
 * Turns a completed work order into an invoice (commit) or shows the invoice it would produce (preview). The conversion is idempotent: a work order that
 * is already invoiced returns its invoice.
 */
final readonly class ConvertWorkOrderToInvoiceCommand
{
    public function __construct(
        public string $workOrderId,
        public bool $preview,
        public ?string $invoiceDate = null,
        public ?string $userId = null,
        public ?string $locale = null,
    ) {
    }
}
