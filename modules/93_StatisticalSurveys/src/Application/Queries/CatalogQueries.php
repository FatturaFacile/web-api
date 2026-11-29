<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\ExportFormat;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;
use Modules\StatisticalSurveys\Domain\Services\SurveyCatalog;
use Modules\StatisticalSurveys\Models\MappingRule;

/**
 * Reads of the survey catalog (surveys with authority, periodicity, formats and sections) and of the mapping rules.
 */
final class CatalogQueries
{
    public function __construct(private readonly SurveyCatalog $catalog) {}

    /**
     * @return array{surveys: list<array<string, mixed>>, authorities: list<string>, export_formats: list<string>}
     */
    public function catalog(): array
    {
        $surveys = [];

        foreach (SurveyCode::cases() as $survey) {
            $surveys[] = [
                'survey_code' => $survey->value,
                'authority' => $survey->authority()->value,
                'periodicity' => $this->catalog->periodicity($survey)->value,
                'export_formats' => array_map(static fn (ExportFormat $f): string => $f->value, $this->catalog->formats($survey)),
                'sections' => $this->catalog->sections($survey),
                'mappable_fields' => array_values(array_map(
                    static fn ($f): array => ['section_code' => $f->section, 'field_code' => $f->field, 'unit' => $f->unit->value],
                    array_filter($this->catalog->fields($survey), static fn ($f): bool => ! $f->isDerived()),
                )),
            ];
        }

        return ['surveys' => $surveys, 'authorities' => Authority::values(), 'export_formats' => ExportFormat::values()];
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, MappingRule>
     */
    public function rules(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = MappingRule::query();

        foreach (['authority', 'survey_code', 'source_domain'] as $column) {
            if (($filters[$column] ?? '') !== '') {
                $query->where($column, $filters[$column]);
            }
        }

        return $query->orderBy('survey_code')->orderBy('section_code')->orderBy('field_code')->orderByRaw('CASE WHEN tenant_id IS NULL THEN 1 ELSE 0 END')->paginate($perPage);
    }
}
