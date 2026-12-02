<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Application\Commands;

use Modules\QualityInspection\Domain\Enums\NcrDisposition;

/**
 * Executes the technical disposition of an NCR and the ERP documents it implies; the cost fields add to the cost of poor quality.
 */
final readonly class ExecuteNcrDispositionCommand
{
    public function __construct(
        public string $ncrId,
        public NcrDisposition $disposition,
        public ?string $notes = null,
        public ?float $scrapCost = null,
        public ?float $reworkLaborCost = null,
        public ?float $reworkMaterialCost = null,
        public ?float $adminCost = null,
        public ?float $returnCost = null,
        public ?string $actorId = null,
    ) {}
}
