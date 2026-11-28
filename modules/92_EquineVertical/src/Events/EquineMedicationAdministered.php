<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Events;

/**
 * A medication was administered: the lot lost the dose (in milliliters); inventory and the REV / OMedV transmission listen to it.
 */
final readonly class EquineMedicationAdministered
{
    public function __construct(
        public string $administrationId,
        public string $dossierId,
        public string $lotId,
        public string $doseMl,
        public string $revChannel,
    ) {}
}
