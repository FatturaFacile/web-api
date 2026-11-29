<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Commands;

/**
 * Complete and sign a pre-purchase examination: all five stages must be done, the legal report is generated and hashed.
 */
final readonly class CompletePrePurchaseExamPpeCommand
{
    public function __construct(
        public string $ppeId,
        public string $suitability,
        public string $finalAssessment,
        public string $signedBy,
    ) {}
}
