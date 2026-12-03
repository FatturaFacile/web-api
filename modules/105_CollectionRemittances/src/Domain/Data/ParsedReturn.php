<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Data;

use Modules\CollectionRemittances\Domain\Enums\ReturnType;
use Modules\CollectionRemittances\Domain\Enums\RTransaction;

/**
 * One return (unpaid, reject, refund, reversal, revocation) found in a bank return file.
 */
final readonly class ParsedReturn
{
    public function __construct(
        public string $endToEndId,
        public string $reasonCode,
        public string $reasonSource,
        public ReturnType $returnType,
        public ?RTransaction $rTransaction,
        public ?string $mandateId = null,
        public ?string $amount = null,
        public ?string $returnDate = null,
        public string $bankCharges = '0.00',
    ) {}
}
