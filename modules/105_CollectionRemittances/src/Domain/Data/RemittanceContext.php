<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Data;

use Modules\CollectionRemittances\Domain\Enums\AccountingMode;
use Modules\CollectionRemittances\Domain\Enums\BatchType;

/**
 * The creditor (the company), the bank and the batch header the file generators need.
 */
final readonly class RemittanceContext
{
    public function __construct(
        public BatchType $batchType,
        public AccountingMode $accountingMode,
        public int $batchNumber,
        public string $remittanceDate,
        public string $executionDate,
        public string $currency,
        public string $creditorName,
        public string $creditorIban,
        public string $creditorFiscalId,
        public string $creditorCountry,
        public ?string $creditorBic = null,
        public ?string $creditorIdentifier = null,
        public ?string $siaCode = null,
        public ?string $creditorAbi = null,
        public ?string $creditorCab = null,
        public ?string $creditorAccountNumber = null,
        public string $creditorStreet = '',
        public string $creditorPostalCode = '',
        public string $creditorCity = '',
        public string $advancePercentage = '0',
        public string $advanceAmount = '0.00',
        public string $factorName = '',
        public string $factorIban = '',
        public string $pain008Version = '001.08',
        public string $bankName = '',
        public ?string $generatedAt = null,
    ) {}
}
