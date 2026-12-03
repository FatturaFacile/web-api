<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Data;

use Modules\CollectionRemittances\Domain\Enums\MandateSequenceType;
use Modules\CollectionRemittances\Domain\Enums\SchemeType;

/**
 * One receivable of a remittance as the file generators need it. Amounts are decimal strings with two decimals.
 */
final readonly class RemittanceLine
{
    public function __construct(
        public string $itemId,
        public string $endToEndId,
        public string $amount,
        public string $dueDate,
        public string $debtorName,
        public string $debtorFiscalId,
        public string $debtorIban,
        public string $invoiceReference,
        public string $invoiceDate,
        public ?string $debtorBic = null,
        public string $debtorStreet = '',
        public string $debtorPostalCode = '',
        public string $debtorCity = '',
        public string $debtorProvince = '',
        public string $debtorCountry = 'IT',
        public ?string $debtorAbi = null,
        public ?string $debtorCab = null,
        public ?string $mandateReference = null,
        public ?string $mandateSignedAt = null,
        public ?MandateSequenceType $sequenceType = null,
        public ?SchemeType $scheme = null,
        public ?string $qrrReference = null,
        public ?string $debtorParticipantId = null,
    ) {}
}
