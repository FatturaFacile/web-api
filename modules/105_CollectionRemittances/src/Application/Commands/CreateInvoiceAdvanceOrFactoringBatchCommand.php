<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Commands;

use Modules\CollectionRemittances\Domain\Enums\BatchType;

/**
 * Invoice advance (anticipo fatture SBF) or factoring (pro soluto / pro solvendo) of open receivables against a bank credit line.
 */
final readonly class CreateInvoiceAdvanceOrFactoringBatchCommand
{
    /**
     * @param  list<string>  $installmentIds
     */
    public function __construct(
        public string $bankAccountId,
        public BatchType $batchType,
        public array $installmentIds,
        public string $remittanceDate,
        public string $executionDate,
        public ?string $advancePercentage = null,
        public ?string $creditLineId = null,
        public ?string $factorName = null,
        public ?string $factorIban = null,
        public int $graceDays = 5,
        public ?string $userId = null,
    ) {}
}
