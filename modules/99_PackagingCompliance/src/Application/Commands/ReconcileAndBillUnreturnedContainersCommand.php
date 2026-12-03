<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Commands;

/**
 * Bills the containers not returned by their due date: the VAT excluded deposit becomes a taxable sale on a sales invoice (draft, or issued when asked).
 */
final readonly class ReconcileAndBillUnreturnedContainersCommand
{
    public function __construct(
        public string $referenceDate,
        public ?string $partnerId = null,
        public bool $emit = false,
        public ?string $userId = null,
    ) {}
}
