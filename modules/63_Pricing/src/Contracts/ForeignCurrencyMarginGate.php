<?php

declare(strict_types=1);

namespace Modules\Pricing\Contracts;

/**
 * Margin check of a sales document on its purchase costs converted at today's spot rate (Issue #455). The pricing guardrail asks it before a
 * quote is approved or accepted and before an order is confirmed; the multi-currency pricing module binds the implementation. Without a binding
 * the check does not exist.
 */
interface ForeignCurrencyMarginGate
{
    /**
     * @param  string  $documentType  `sales_quote` or `sales_order`
     *
     * @throws \Throwable when a line is below its minimum margin and no manager unlocked it
     */
    public function assertDocumentAllowed(string $documentType, object $document): void;
}
