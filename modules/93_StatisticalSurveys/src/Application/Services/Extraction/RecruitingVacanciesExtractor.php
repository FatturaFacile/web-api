<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

use Illuminate\Database\Query\Builder;
use Illuminate\Support\Facades\DB;
use Modules\StatisticalSurveys\Domain\Enums\LineageKind;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;

/**
 * Open positions (posti vacanti / offene Stellen) of the recruiting module at the end of the window: published or internal openings that were
 * published up to that day and not closed yet, counted as openings less hires. The qualitative questions of the surveys (`manual_input`) have no source:
 * they carry the configured default and are answered by a manual override.
 */
final class RecruitingVacanciesExtractor extends AbstractExtractor
{
    public function domain(): SourceDomain
    {
        return SourceDomain::HR_ATS_VACANCIES;
    }

    protected function kind(ExtractionSpec $spec): LineageKind
    {
        return $spec->metric() === 'manual_input' ? LineageKind::NONE : LineageKind::VACANCIES;
    }

    protected function columns(ExtractionSpec $spec): array
    {
        return [$this->col('reference'), $this->col('description'), $this->col('event_date', 'date'), $this->col('openings', 'number'), $this->col('hires', 'number'), $this->col('amount', 'number')];
    }

    protected function query(ExtractionSpec $spec): ?Builder
    {
        if ($spec->metric() === 'manual_input') {
            return DB::query()->selectRaw('? as id, ? as subject_key, ? as amount', ['manual', 'manual', (float) $spec->criterion('default_value', 0)]);
        }

        if (! $this->hasTables(['rec_job_openings'])) {
            return null;
        }

        $end = $spec->toDate();

        return $this->table('rec_job_openings', 'o', $spec)
            ->whereIn('o.status', (array) config('statistical_surveys.open_vacancy_statuses'))
            ->whereRaw('DATE(o.published_at) <= ?', [$end])
            ->where(fn (Builder $q) => $q->whereNull('o.closed_at')->orWhereRaw('DATE(o.closed_at) > ?', [$end]))
            ->selectRaw('o.id as id, o.id as subject_key, o.reference as reference, o.location_site as description, o.published_at as event_date, o.openings_count as openings, o.hires_count as hires, CASE WHEN COALESCE(o.openings_count, 1) - COALESCE(o.hires_count, 0) > 0 THEN COALESCE(o.openings_count, 1) - COALESCE(o.hires_count, 0) ELSE 0 END as amount');
    }
}
