<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services;

use App\Models\Tenant;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\StatisticalSurveys\Application\Services\Extraction\ExtractionSpec;
use Modules\StatisticalSurveys\Application\Services\Extraction\ExtractorRegistry;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\ExportFormat;
use Modules\StatisticalSurveys\Domain\Enums\LineageKind;
use Modules\StatisticalSurveys\Domain\Enums\PlausibilityStatus;
use Modules\StatisticalSurveys\Domain\Exceptions\StatisticalSurveysException;
use Modules\StatisticalSurveys\Domain\Services\FormulaEvaluator;
use Modules\StatisticalSurveys\Domain\Services\RoundingPolicy;
use Modules\StatisticalSurveys\Domain\Services\SurveyCatalog;
use Modules\StatisticalSurveys\Domain\ValueObjects\ReferencePeriod;
use Modules\StatisticalSurveys\Models\DeclarationRun;
use Modules\StatisticalSurveys\Models\FieldValue;
use Modules\StatisticalSurveys\Models\Obligation;

/**
 * Compiles an obligation into a new declaration run: every mapped field is extracted from the operational data with its mapping rule and rounded with the
 * official rule, the derived totals are computed from the declared values, the lineage of every figure is stored for the drill-down and the plausibility
 * engine runs on the result. Every compilation creates a new run; earlier runs stay as history.
 */
final class SurveyCompiler
{
    public function __construct(
        private readonly SurveyCatalog $catalog,
        private readonly MappingRuleResolver $rules,
        private readonly ExtractorRegistry $extractors,
        private readonly RoundingPolicy $rounding,
        private readonly FormulaEvaluator $formulas,
        private readonly RunRecalculator $recalculator,
    ) {}

    public function compile(Obligation $obligation, ?ExportFormat $format, ?string $userId): DeclarationRun
    {
        if ($obligation->status->isFrozen()) {
            throw StatisticalSurveysException::because('obligation_frozen', [], 409);
        }

        $survey = $obligation->survey_code;
        $format ??= $this->catalog->defaultFormat($survey);

        if (! in_array($format, $this->catalog->formats($survey), true)) {
            throw StatisticalSurveysException::because('invalid_export_format', ['format' => $format->value]);
        }

        $period = ReferencePeriod::forSurvey($survey, $obligation->reference_period);
        $country = Tenant::query()->whereKey($obligation->tenant_id)->value('country');
        $home = strtoupper(is_string($country) && $country !== '' ? $country : ($obligation->authority === Authority::UST_BFS_CH ? 'CH' : 'IT'));
        $rules = $this->rules->forSurvey($survey);

        return DB::transaction(function () use ($obligation, $format, $userId, $survey, $period, $home, $rules): DeclarationRun {
            $run = DeclarationRun::query()->create([
                'tenant_id' => $obligation->tenant_id,
                'obligation_id' => $obligation->getKey(),
                'run_number' => (int) DeclarationRun::query()->where('obligation_id', $obligation->getKey())->withTrashed()->max('run_number') + 1,
                'compiled_at' => Carbon::now(),
                'compiled_by_user_id' => $userId,
                'export_format' => $format,
                'plausibility_status' => PlausibilityStatus::PASSED,
                'plausibility_results' => [],
            ]);

            $effective = [];

            foreach ($this->catalog->fields($survey) as $order => $definition) {
                if ($definition->isDerived()) {
                    $raw = $this->formulas->evaluate($definition, $effective);
                    $rounded = $this->rounding->round($raw, $definition->rounding);
                    $rule = null;
                    $lineage = [
                        'kind' => LineageKind::NONE->value,
                        'available' => true,
                        'formula' => $definition->formula,
                        'components' => $this->formulas->components($definition),
                    ];
                } else {
                    $rule = $rules[$definition->field];
                    $spec = $this->spec($obligation, $period, $rule, $home);
                    $result = $this->extractors->for($rule->domain)->extract($spec);
                    $raw = $result->value;
                    $rounded = $this->rounding->round($raw, $rule->rounding);
                    $lineage = $result->lineage + ['rule_origin' => $rule->origin, 'rule_id' => $rule->id, 'rounding' => $rule->rounding->value];
                }

                FieldValue::query()->create([
                    'tenant_id' => $obligation->tenant_id,
                    'declaration_run_id' => $run->getKey(),
                    'section_code' => $definition->section,
                    'field_code' => $definition->field,
                    'field_label_key' => $definition->labelKey(),
                    'unit' => $definition->unit->value,
                    'sort_order' => $order,
                    'computed_raw_value' => round($raw, 4),
                    'rounded_official_value' => $rounded,
                    'drilldown_lineage' => $lineage,
                ]);

                $effective[$definition->field] = $rounded;
            }

            return $this->recalculator->recalculate($run);
        });
    }

    private function spec(Obligation $obligation, ReferencePeriod $period, ResolvedRule $rule, string $home): ExtractionSpec
    {
        $window = ($rule->criteria['window'] ?? null) === 'YEAR' ? $period->fullYear() : $period;

        return new ExtractionSpec((string) $obligation->tenant_id, $home, $rule->domain, $window->from, $window->to, $rule->criteria, $rule->aggregation, $rule->sign);
    }
}
