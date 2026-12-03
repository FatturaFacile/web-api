<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\Sdd;

/**
 * One direct debit of a pain.008 file. `amendment` carries the original mandate data when the mandate was changed since
 * its last collection (`AmdmntInd` and `AmdmntInfDtls`).
 */
final readonly class Pain008Transaction
{
    /**
     * @param  array{original_mandate_id?: string|null, original_debtor_iban?: string|null}|null  $amendment
     */
    public function __construct(
        public string $endToEndId,
        public string $amount,
        public string $sequenceType,
        public string $mandateId,
        public string $signatureDate,
        public string $debtorName,
        public string $debtorIban,
        public ?string $debtorBic = null,
        public ?string $remittanceInfo = null,
        public ?array $amendment = null,
    ) {}
}
