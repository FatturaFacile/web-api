<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Commands;

/**
 * Settles at maturity the items of the batches that got no unpaid return within the grace days.
 */
final readonly class SettleMaturedRemittanceItemsCommand
{
    public function __construct(
        public string $asOf,
        public ?string $batchId = null,
        public ?string $userId = null,
    ) {}
}
