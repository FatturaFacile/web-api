<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Commands;

/**
 * Recalculates the environmental lines (packaging contributions, container deposits, legal notices) of a draft sales invoice. Idempotent: the lines of an earlier
 * run are replaced, never added twice.
 */
final readonly class AppendEnvironmentalContributionsToInvoiceCommand
{
    public function __construct(public string $invoiceId, public ?string $userId = null) {}
}
