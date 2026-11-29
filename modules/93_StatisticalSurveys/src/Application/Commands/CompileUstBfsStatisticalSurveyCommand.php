<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Commands;

use Modules\StatisticalSurveys\Domain\Enums\ExportFormat;

/**
 * Compile a Swiss Federal Statistical Office survey (LSE / RSS, BESTA, WS, HESTA) of an obligation into a new declaration run.
 */
final readonly class CompileUstBfsStatisticalSurveyCommand
{
    public function __construct(
        public string $obligationId,
        public ?ExportFormat $exportFormat = null,
        public ?string $userId = null,
    ) {}
}
