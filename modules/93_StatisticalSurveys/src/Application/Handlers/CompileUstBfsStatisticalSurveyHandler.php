<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Handlers;

use Modules\StatisticalSurveys\Application\Commands\CompileUstBfsStatisticalSurveyCommand;
use Modules\StatisticalSurveys\Application\Services\SurveyCompiler;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Exceptions\StatisticalSurveysException;
use Modules\StatisticalSurveys\Models\DeclarationRun;
use Modules\StatisticalSurveys\Models\Obligation;

/**
 * Handler of CompileUstBfsStatisticalSurveyCommand: only obligations of the Swiss Federal Statistical Office can be compiled here.
 */
final class CompileUstBfsStatisticalSurveyHandler
{
    public function __construct(private readonly SurveyCompiler $compiler) {}

    public function handle(CompileUstBfsStatisticalSurveyCommand $command): DeclarationRun
    {
        $obligation = Obligation::query()->find($command->obligationId) ?? throw StatisticalSurveysException::because('obligation_not_found', [], 404);

        if ($obligation->authority !== Authority::UST_BFS_CH) {
            throw StatisticalSurveysException::because('wrong_authority', ['authority' => $obligation->authority->value]);
        }

        return $this->compiler->compile($obligation, $command->exportFormat, $command->userId);
    }
}
