<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services;

use App\Services\Tenancy\TenantContext;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;
use Modules\StatisticalSurveys\Domain\Services\SurveyCatalog;
use Modules\StatisticalSurveys\Models\MappingRule;

/**
 * Resolves the mapping rule of every mapped field of a survey: a rule of the active company wins over the system default rule (no tenant), which wins
 * over the default of the survey catalog (so that a compilation works before the reference data are seeded).
 */
final class MappingRuleResolver
{
    public function __construct(private readonly SurveyCatalog $catalog, private readonly TenantContext $tenant) {}

    /**
     * @return array<string, ResolvedRule>
     */
    public function forSurvey(SurveyCode $survey): array
    {
        $tenantId = $this->tenant->getTenantId();
        $rows = MappingRule::query()->where('survey_code', $survey->value)->get();
        $byField = [];

        foreach ($rows as $row) {
            $own = $tenantId !== null && (string) $row->tenant_id === (string) $tenantId;
            $current = $byField[$row->field_code] ?? null;

            if ($current === null || ($own && ! $current['own'])) {
                $byField[$row->field_code] = ['own' => $own, 'row' => $row];
            }
        }

        $resolved = [];

        foreach ($this->catalog->fields($survey) as $definition) {
            if ($definition->isDerived() || $definition->domain === null) {
                continue;
            }

            $entry = $byField[$definition->field] ?? null;

            $resolved[$definition->field] = $entry === null
                ? new ResolvedRule(null, $definition->domain, $definition->criteria, $definition->aggregation, $definition->rounding, $definition->sign, 'catalog')
                : new ResolvedRule(
                    (string) $entry['row']->getKey(),
                    $entry['row']->source_domain,
                    (array) $entry['row']->source_filter_criteria,
                    $entry['row']->aggregation_method,
                    $entry['row']->rounding_rule,
                    $entry['row']->sign_multiplier,
                    $entry['own'] ? 'tenant' : 'system',
                );
        }

        return $resolved;
    }
}
