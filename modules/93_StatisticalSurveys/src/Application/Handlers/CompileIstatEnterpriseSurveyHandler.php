<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Handlers;

use Modules\StatisticalSurveys\Application\Commands\CompileIstatEnterpriseSurveyCommand;
use Modules\StatisticalSurveys\Application\Services\SurveyCompiler;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Exceptions\StatisticalSurveysException;
use Modules\StatisticalSurveys\Models\DeclarationRun;
use Modules\StatisticalSurveys\Models\Obligation;

/**
 * Handler of CompileIstatEnterpriseSurveyCommand: only obligations of ISTAT can be compiled here.
 */
final class CompileIstatEnterpriseSurveyHandler
{
    public function __construct(private readonly SurveyCompiler $compiler) {}

    public function handle(CompileIstatEnterpriseSurveyCommand $command): DeclarationRun
    {
        $obligation = Obligation::query()->find($command->obligationId) ?? throw StatisticalSurveysException::because('obligation_not_found', [], 404);

        if ($obligation->authority !== Authority::ISTAT_IT) {
            throw StatisticalSurveysException::because('wrong_authority', ['authority' => $obligation->authority->value]);
        }

        return $this->compiler->compile($obligation, $command->exportFormat, $command->userId);
    }
}
