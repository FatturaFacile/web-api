<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Application\Commands;

use Modules\QualityInspection\Domain\Enums\NcrSeverity;
use Modules\QualityInspection\Domain\Enums\NcrSource;

/**
 * Opens an NCR and puts the affected lot into quarantine.
 */
final readonly class OpenNonConformanceReportCommand
{
    public function __construct(
        public string $title,
        public NcrSource $source,
        public NcrSeverity $severity,
        public ?string $description = null,
        public ?string $inspectionId = null,
        public ?string $productId = null,
        public ?string $lotId = null,
        public ?string $lotCode = null,
        public ?string $serialNumber = null,
        public ?string $supplierId = null,
        public ?string $customerId = null,
        public float $quantity = 0.0,
        public ?string $unit = null,
        public ?string $originLocationId = null,
        public float $unitCost = 0.0,
        public string $currency = 'CHF',
        public ?string $actorId = null,
    ) {}
}
