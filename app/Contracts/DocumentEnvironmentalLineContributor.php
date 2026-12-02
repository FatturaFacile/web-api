<?php

declare(strict_types=1);

namespace App\Contracts;

/**
 * Supplementary environmental lines of a sales document supplied by a module (packaging contributions CONAI / SWICO / SENS / INOBAT / VetroSwiss and the
 * deposits of returnable containers). The invoicing service appends the lines to a new draft and lets the module book them once the lines are stored.
 */
interface DocumentEnvironmentalLineContributor
{
    /**
     * @param  array<string, mixed>  $header  tenant_id, contact_id, date, currency, invoice_type, delivery_note_id of the document
     * @param  array<int, array<string, mixed>>  $items  the lines of the document (product_id, quantity, unit_price, tax_rate, discount_percentage)
     * @return array{items: list<array<string, mixed>>, notes: string|null, bookings: list<array<string, mixed>>}
     *                                                                                                            the lines to append, the legal notice to add to the notes and the opaque bookings handed back to book()
     */
    public function linesFor(array $header, array $items): array;

    /**
     * Books the contributions and the deposits of a stored document (invoice items carry the environmental_line key given in the line).
     *
     * @param  list<array<string, mixed>>  $bookings  the bookings returned by linesFor()
     */
    public function book(string $invoiceId, array $bookings): void;
}
