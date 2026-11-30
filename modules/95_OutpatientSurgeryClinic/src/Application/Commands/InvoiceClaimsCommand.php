<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Create the invoice of every claim of the episode through the invoicing engine.
 */
final readonly class InvoiceClaimsCommand
{
    /**
     * @param  array<int|string, string>  $payerContacts
     */
    public function __construct(
        public string $procedureId,
        public array $payerContacts,
        public ?string $userId,
    ) {}
}
