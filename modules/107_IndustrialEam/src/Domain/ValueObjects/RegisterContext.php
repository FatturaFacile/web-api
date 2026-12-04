<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\ValueObjects;

use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\TaxCreditProgram;

/**
 * What a safety strategy needs to judge a completed work order and to build the register entry, without any model.
 */
final readonly class RegisterContext
{
    public function __construct(
        public string $assetCode,
        public string $assetName,
        public string $maintenanceType,
        public string $workOrderNumber,
        public bool $requiresLoto,
        public bool $permitSigned,
        public int $lotoStepsDone,
        public int $lotoStepsTotal,
        public int $downtimeMinutes,
        public TaxCreditProgram $taxCreditProgram,
        public ?string $appraisalReference,
        public ?string $appraisalDate,
        public ?InspectionOutcome $outcomeOverride = null,
    ) {}
}
