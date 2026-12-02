<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\ValueObjects;

use Modules\SoftwareMspOperations\Domain\Enums\FindingFlag;

/**
 * One line of the comparison between what the distributor bills us and what we bill the customer.
 */
final readonly class ReconciliationFinding
{
    public function __construct(
        public FindingFlag $flag,
        public ?string $distributorLineId,
        public ?string $customerId,
        public ?string $cloudSubscriptionId,
        public string $sku,
        public string $distributorQuantity,
        public string $billedQuantity,
        public string $unitCost,
        public string $unitPrice,
        public string $costTotal,
        public string $revenueTotal,
        public string $marginPercent,
        public string $leakageAmount,
    ) {}
}
