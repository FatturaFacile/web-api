<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Events;

/**
 * Dispatched when the vendor rating tier of a supplier changes (including the first rating). Other modules may listen to
 * it, for example to hold orders of a BLOCKED supplier; the rating itself never changes the supplier of the procurement
 * module. Tiers are the VendorRatingTier values, null meaning unrated.
 */
final readonly class VendorRatingTierChanged
{
    public function __construct(
        public string $tenantId,
        public string $supplierId,
        public ?string $previousTier,
        public ?string $tier,
        public ?string $score,
        public string $snapshotId,
    ) {}
}
