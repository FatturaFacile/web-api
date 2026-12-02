<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Events;

use Modules\BillsPortfolio\Domain\Enums\DossierKind;

/**
 * An effect came back from the bank, the supplier or the customer: recalled, unpaid or protested. The listeners block the commercial credit of the
 * customer and record the unpaid in its collection rating.
 */
final readonly class EffectReturned
{
    public function __construct(
        public string $tenantId,
        public string $effectId,
        public string $dossierId,
        public ?string $customerId,
        public DossierKind $kind,
        public string $amount,
        public string $eventDate,
        public ?string $userId,
    ) {}
}
