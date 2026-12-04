<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Contracts;

/**
 * The invoicing engine, the single writer of the sales documents (the same one the other verticals use).
 */
interface WorkOrderInvoiceGateway
{
    /**
     * Creates the draft invoice and returns its id and number.
     *
     * @param  array<string, mixed>  $header
     * @param  list<array<string, mixed>>  $items
     * @return array{id: string, number: string|null}
     */
    public function createInvoice(array $header, array $items): array;
}
