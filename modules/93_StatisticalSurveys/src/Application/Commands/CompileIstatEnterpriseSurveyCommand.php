<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Commands;

use Modules\StatisticalSurveys\Domain\Enums\ExportFormat;

/**
 * Compile an ISTAT enterprise survey (SCI / PMI, VELA, FOI, DETT) of an obligation into a new declaration run.
 */
final readonly class CompileIstatEnterpriseSurveyCommand
{
    public function __construct(
        public string $obligationId,
        public ?ExportFormat $exportFormat = null,
        public ?string $userId = null,
    ) {}
}
