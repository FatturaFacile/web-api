<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Commands;

use Modules\ManufacturingCosting\Domain\Enums\LedgerEntryType;

/**
 * Posts one movement into the WIP of a production order: material issued or returned, labor or machine time, a subcontracted phase received, overhead
 * absorbed or a by-product recovered. `amount` is the actual cost of the posting (positive; a return is posted with its own type); `postToGl` is false
 * when the originating document already posted its journal entry (`journalEntryId`).
 */
final readonly class PostWipMaterialAndTimeConsumptionCommand
{
    public function __construct(
        public string $productionOrderId,
        public LedgerEntryType $entryType,
        public string $amount,
        public string $quantity = '0',
        public ?string $minutes = null,
        public ?string $postingDate = null,
        public ?string $sourceType = null,
        public ?string $sourceId = null,
        public ?string $mfgItemId = null,
        public ?string $workCenterId = null,
        public ?string $standardRate = null,
        public ?string $description = null,
        public bool $postToGl = false,
        public ?string $journalEntryId = null,
        public ?string $actorUserId = null,
    ) {}
}
