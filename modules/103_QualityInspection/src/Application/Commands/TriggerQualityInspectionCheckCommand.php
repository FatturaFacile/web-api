<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Application\Commands;

use Modules\QualityInspection\Domain\Enums\TriggerStage;

/**
 * Opens the mandatory inspections of the plans that apply to a product at a stage of the flow (manually or from a domain event).
 */
final readonly class TriggerQualityInspectionCheckCommand
{
    public function __construct(
        public TriggerStage $stage,
        public ?string $productId,
        public float $quantity,
        public ?string $sourceType = null,
        public ?string $sourceId = null,
        public ?string $sourceReference = null,
        public ?string $lotId = null,
        public ?string $lotCode = null,
        public ?string $serialNumber = null,
        public ?string $supplierId = null,
        public ?string $customerId = null,
        public ?string $inspectorId = null,
        public ?string $controlPlanId = null,
        public ?string $actorId = null,
    ) {}
}
