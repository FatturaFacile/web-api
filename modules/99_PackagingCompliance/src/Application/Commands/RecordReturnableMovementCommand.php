<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Commands;

use Modules\PackagingCompliance\Domain\Enums\MovementType;
use Modules\PackagingCompliance\Domain\Enums\PartnerRole;

/**
 * Records a manual movement of returnable containers: a delivery, a return, a carrier transfer (a delivery with the carrier as partner) or an adjustment.
 */
final readonly class RecordReturnableMovementCommand
{
    public function __construct(
        public string $partnerId,
        public PartnerRole $partnerRole,
        public string $containerTypeId,
        public MovementType $movementType,
        public string $quantity,
        public string $documentDate,
        public string $documentType = 'manual',
        public ?string $documentId = null,
        public ?string $notes = null,
        public ?string $userId = null,
    ) {}
}
