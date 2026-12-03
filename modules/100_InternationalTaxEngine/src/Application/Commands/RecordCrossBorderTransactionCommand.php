<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxDeterminationInput;

/**
 * Determine the treatment of a posted document line and record it in the cross-border ledger: the thresholds, the dashboard and the OSS / IOSS returns
 * read the ledger. A credit note passes the amounts of the credited line and is stored with the opposite sign.
 */
final readonly class RecordCrossBorderTransactionCommand
{
    public function __construct(
        public TaxDeterminationInput $input,
        public string $documentNumber,
        public string $documentType = 'invoice',
        public ?string $invoiceId = null,
        public ?string $actorUserId = null,
    ) {}
}
