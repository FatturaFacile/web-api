<?php

declare(strict_types=1);

namespace Modules\Procurement\Contracts;

/**
 * Port towards the supplier ledger (accounts payable): the open item of an invoice that fails the 3-way match is
 * blocked, put in dispute when a credit note is requested, and released when the match is resolved or overridden.
 * Only holds placed through this port (marked with the reason prefix) are ever released by it, so a manual
 * administrative block of an accountant is never lifted by a matching run.
 */
interface InvoiceHoldGatewayInterface
{
    /** Prefix of the hold reason of every hold placed by the matching. */
    public const string ReasonPrefix = '3-way match: ';

    /**
     * Blocks the open item of the invoice (or puts it in dispute). Returns false when the invoice has no open item with
     * a balance, or the item is held by someone else.
     */
    public function hold(string $tenantId, string $passiveInvoiceId, bool $dispute, string $reason, ?string $actorId): bool;

    /**
     * Releases the hold placed by the matching. Returns false when there was none.
     */
    public function release(string $tenantId, string $passiveInvoiceId, string $reason, ?string $actorId): bool;
}
