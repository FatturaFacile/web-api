<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services;

use Illuminate\Support\Facades\Storage;
use Modules\StatisticalSurveys\Domain\Enums\CheckSeverity;
use Modules\StatisticalSurveys\Domain\Enums\ObligationStatus;
use Modules\StatisticalSurveys\Domain\Enums\PlausibilityStatus;
use Modules\StatisticalSurveys\Domain\Services\FormulaEvaluator;
use Modules\StatisticalSurveys\Domain\Services\RoundingPolicy;
use Modules\StatisticalSurveys\Domain\Services\SurveyCatalog;
use Modules\StatisticalSurveys\Domain\Services\SurveyPlausibilityValidatorService;
use Modules\StatisticalSurveys\Domain\ValueObjects\CheckResult;
use Modules\StatisticalSurveys\Models\DeclarationRun;

/**
 * Recomputes the derived totals of a run from the declared values of their components (so that a manual override flows into the totals), re-runs the
 * plausibility engine, flags the fields of the failed checks and keeps the status of the obligation in step. A change invalidates a generated file.
 */
final class RunRecalculator
{
    public function __construct(
        private readonly SurveyCatalog $catalog,
        private readonly FormulaEvaluator $formulas,
        private readonly RoundingPolicy $rounding,
        private readonly SurveyPlausibilityValidatorService $validator,
    ) {}

    public function recalculate(DeclarationRun $run): DeclarationRun
    {
        $run->loadMissing('obligation');
        $obligation = $run->obligation;
        $survey = $obligation->survey_code;
        $fields = $run->fields()->get();
        $effective = [];

        foreach ($fields as $field) {
            $definition = $this->catalog->field($survey, $field->field_code);

            if ($definition !== null && $definition->isDerived() && ! $field->is_overridden) {
                $raw = $this->formulas->evaluate($definition, $effective);
                $field->computed_raw_value = round($raw, 4);
                $field->rounded_official_value = $this->rounding->round($raw, $definition->rounding);
                $field->save();
            }

            $effective[$field->field_code] = $field->effectiveValue();
        }

        $results = $this->validator->validate($survey, $effective);
        $flagged = [];

        foreach ($results as $result) {
            if ($result->severity !== CheckSeverity::OK) {
                array_push($flagged, ...$result->fieldCodes);
            }
        }

        foreach ($fields as $field) {
            $flag = in_array($field->field_code, $flagged, true);

            if ($field->has_plausibility_flag !== $flag) {
                $field->has_plausibility_flag = $flag;
                $field->save();
            }
        }

        $status = $this->validator->statusOf($results);
        $run->plausibility_results = array_map(static fn (CheckResult $r): array => $r->toArray(), $results);
        $run->plausibility_status = $status;

        if ($run->generated_file_path !== null) {
            Storage::disk((string) config('statistical_surveys.disk'))->delete($run->generated_file_path);
            $run->generated_file_path = null;
            $run->generated_file_checksum = null;
        }

        $run->save();

        if (! $obligation->status->isFrozen()) {
            $obligation->status = $status === PlausibilityStatus::PASSED ? ObligationStatus::DRAFT_COMPILED : ObligationStatus::PLAUSIBILITY_WARNING;
            $obligation->save();
        }

        return $run;
    }
}
