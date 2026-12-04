<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Commands;

use Modules\CollectionRemittances\Domain\Enums\AccountingMode;
use Modules\CollectionRemittances\Domain\Enums\BatchType;

/**
 * Builds a remittance from open installments, generates the bank file and posts the Prima Nota.
 */
final readonly class GenerateCollectionRemittanceFileCommand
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
        public ?AccountingMode $accountingMode = null,
        public ?string $advancePercentage = null,
        public ?string $creditLineId = null,
        public int $graceDays = 5,
        public string $pain008Version = '001.08',
        public ?string $siaCode = null,
        public ?string $factorName = null,
        public ?string $factorIban = null,
        public ?string $userId = null,
    ) {}
}
