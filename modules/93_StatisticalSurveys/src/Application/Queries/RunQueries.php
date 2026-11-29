<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Queries;

use App\Models\Tenant;
use Modules\StatisticalSurveys\Application\Services\Extraction\DrilldownPage;
use Modules\StatisticalSurveys\Application\Services\Extraction\ExtractionSpec;
use Modules\StatisticalSurveys\Application\Services\Extraction\ExtractorRegistry;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\LineageKind;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;
use Modules\StatisticalSurveys\Domain\Exceptions\StatisticalSurveysException;
use Modules\StatisticalSurveys\Models\DeclarationRun;
use Modules\StatisticalSurveys\Models\FieldValue;

/**
 * Reads of the declaration runs: the run with its questionnaire, the history of an obligation and the paginated drill-down of a figure, which replays the
 * stored lineage query against the source tables.
 */
final class RunQueries
{
    public function __construct(private readonly ExtractorRegistry $extractors) {}

    public function run(string $runId): DeclarationRun
    {
        return DeclarationRun::query()->with(['obligation', 'fields'])->find($runId) ?? throw StatisticalSurveysException::because('run_not_found', [], 404);
    }

    /**
     * @return list<DeclarationRun>
     */
    public function history(string $obligationId): array
    {
        return DeclarationRun::query()->with('obligation')->where('obligation_id', $obligationId)->orderByDesc('run_number')->get()->all();
    }

    /**
     * @return array{lineage_kind: string, lineage_summary: array<string, mixed>, formula_key: string, page: DrilldownPage}
     */
    public function drilldown(DeclarationRun $run, FieldValue $field, int $page, int $perPage): array
    {
        $lineage = (array) $field->drilldown_lineage;
        $kind = (string) ($lineage['kind'] ?? LineageKind::NONE->value);
        $summary = [
            'record_count' => (int) ($lineage['record_count'] ?? 0),
            'sample_ids' => (array) ($lineage['sample_ids'] ?? []),
            'raw_total' => (float) ($lineage['summary']['raw_total'] ?? 0),
            'from' => $lineage['from'] ?? null,
            'to' => $lineage['to'] ?? null,
            'available' => (bool) ($lineage['available'] ?? false),
            'components' => (array) ($lineage['components'] ?? []),
        ];

        if ($kind === LineageKind::NONE->value || ! isset($lineage['domain'])) {
            return ['lineage_kind' => $kind, 'lineage_summary' => $summary, 'formula_key' => 'STATSURVEY.FORMULA.DERIVED', 'page' => new DrilldownPage([], [], 0)];
        }

        $country = Tenant::query()->whereKey($run->tenant_id)->value('country');
        $home = strtoupper(is_string($country) && $country !== '' ? $country : ($run->obligation->authority === Authority::UST_BFS_CH ? 'CH' : 'IT'));
        $spec = ExtractionSpec::fromLineage($lineage, (string) $run->tenant_id, $home);
        $result = $this->extractors->for(SourceDomain::from((string) $lineage['domain']))->drilldown($spec, $page, $perPage);

        return ['lineage_kind' => $kind, 'lineage_summary' => $summary, 'formula_key' => 'STATSURVEY.FORMULA.'.$spec->domain->value, 'page' => $result];
    }
}
