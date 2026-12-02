<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Commands;

/**
 * Internal transfer invoice of goods or services between two separate VAT activities of the same company (Art. 36 co. 5 DPR 633/72).
 */
final readonly class IssueArt36InternalTransferInvoiceCommand
{
    public function __construct(
        public string $fromActivityId,
        public string $toActivityId,
        public string $transferDate,
        public float $taxableAmount,
        public float $vatRate,
        public string $description,
        public ?string $branchId = null,
        public ?string $userId = null,
    ) {}
}
