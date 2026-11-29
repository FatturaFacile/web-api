<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Handlers;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\ObligationStatus;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;
use Modules\StatisticalSurveys\Domain\Exceptions\StatisticalSurveysException;
use Modules\StatisticalSurveys\Domain\Services\DeadlineCalendar;
use Modules\StatisticalSurveys\Domain\Services\SurveyCatalog;
use Modules\StatisticalSurveys\Domain\ValueObjects\ReferencePeriod;
use Modules\StatisticalSurveys\Models\Obligation;

/**
 * Manages the survey obligations: manual entries with consistency rules (survey of the authority, period format of the periodicity, no duplicate) and the
 * generation of the statutory calendar of a year for the Swiss and/or Italian surveys that are relevant for the company.
 */
final class ObligationHandler
{
    public function __construct(
        private readonly SurveyCatalog $catalog,
        private readonly DeadlineCalendar $calendar,
        private readonly TenantContext $tenant,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): Obligation
    {
        $this->assertConsistent($data);
        $this->assertNotDuplicate($data, null);

        return Obligation::query()->create($this->attributes($data) + [
            'tenant_id' => $this->tenant->getTenantId(),
            'status' => ObligationStatus::PENDING,
            'created_by' => $userId,
        ]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): Obligation
    {
        $obligation = $this->find($id);

        if ($obligation->status->isFrozen()) {
            throw StatisticalSurveysException::because('obligation_frozen', [], 409);
        }

        $merged = array_merge($obligation->only(['authority', 'survey_code', 'periodicity', 'reference_year', 'reference_period', 'legal_entity_id']), $data);
        $merged = array_map(static fn (mixed $value): mixed => $value instanceof \BackedEnum ? $value->value : $value, $merged);

        $this->assertConsistent($merged);
        $this->assertNotDuplicate($merged, $obligation->getKey());
        $obligation->fill($this->attributes($data) + ['updated_by' => $userId])->save();

        return $obligation->refresh();
    }

    public function delete(string $id): void
    {
        $obligation = $this->find($id);

        if ($obligation->status->isFrozen()) {
            throw StatisticalSurveysException::because('obligation_frozen', [], 409);
        }

        DB::transaction(function () use ($obligation): void {
            $obligation->runs()->get()->each->delete();
            $obligation->delete();
        });
    }

    /**
     * Creates the obligations of a year; existing ones are kept. Without authorities the company country decides (CH: UST/BFS, IT: ISTAT, other: both).
     * Surveys without a source in the company (no employees, no web or counter sales, no stays) are left out unless `include_all` is set.
     *
     * @param  list<Authority>|null  $authorities
     * @return array{created: list<Obligation>, skipped: int}
     */
    public function seedCalendar(int $year, ?array $authorities, ?string $legalEntityId, bool $includeAll, ?string $userId): array
    {
        $authorities ??= $this->authoritiesOfCompany();
        $created = [];
        $skipped = 0;

        foreach ($this->calendar->forYear($year, $authorities) as $row) {
            $data = ['survey_code' => $row['survey_code']->value, 'reference_period' => $row['reference_period'], 'legal_entity_id' => $legalEntityId];

            if (! $includeAll && ! $this->isRelevant($row['survey_code'])) {
                $skipped++;

                continue;
            }

            if ($this->exists($data, null)) {
                $skipped++;

                continue;
            }

            $created[] = Obligation::query()->create([
                'tenant_id' => $this->tenant->getTenantId(),
                'legal_entity_id' => $legalEntityId,
                'authority' => $row['authority'],
                'survey_code' => $row['survey_code'],
                'periodicity' => $row['periodicity'],
                'reference_year' => $row['reference_year'],
                'reference_period' => $row['reference_period'],
                'mandatory_deadline' => $row['mandatory_deadline'],
                'is_sanctionable' => $row['is_sanctionable'],
                'status' => ObligationStatus::PENDING,
                'created_by' => $userId,
            ]);
        }

        return ['created' => $created, 'skipped' => $skipped];
    }

    private function find(string $id): Obligation
    {
        return Obligation::query()->find($id) ?? throw StatisticalSurveysException::because('obligation_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        return array_intersect_key($data, array_flip([
            'legal_entity_id', 'authority', 'survey_code', 'periodicity', 'reference_year', 'reference_period', 'mandatory_deadline', 'is_sanctionable', 'notes',
        ]));
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertConsistent(array $data): void
    {
        $survey = SurveyCode::from((string) $data['survey_code']);

        if ($survey->authority()->value !== (string) $data['authority']) {
            throw StatisticalSurveysException::because('survey_authority_mismatch', ['survey' => $survey->value]);
        }

        $period = (string) $data['reference_period'];

        if (! ReferencePeriod::isValid($period) || ! str_starts_with($period, (string) $data['reference_year'])) {
            throw StatisticalSurveysException::because('invalid_reference_period', ['period' => $period]);
        }

        $periodicity = $this->catalog->periodicity($survey);
        $shape = match ($periodicity->value) {
            'MONTHLY' => '/^\d{4}-(0[1-9]|1[0-2])$/',
            'QUARTERLY' => '/^\d{4}-Q[1-4]$/',
            default => '/^\d{4}$/',
        };

        if ((string) $data['periodicity'] !== $periodicity->value || preg_match($shape, $period) !== 1) {
            throw StatisticalSurveysException::because('invalid_reference_period', ['period' => $period]);
        }

        if ($periodicity->value === 'BIENNIAL_EVEN_YEARS' && (int) $data['reference_year'] % 2 !== 0) {
            throw StatisticalSurveysException::because('biennial_even_year_required', ['year' => $data['reference_year']]);
        }
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertNotDuplicate(array $data, ?string $ignoreId): void
    {
        if ($this->exists($data, $ignoreId)) {
            throw StatisticalSurveysException::because('duplicate_obligation', ['survey' => $data['survey_code'], 'period' => $data['reference_period']], 409);
        }
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function exists(array $data, ?string $ignoreId): bool
    {
        return Obligation::query()
            ->where('survey_code', $data['survey_code'])
            ->where('reference_period', $data['reference_period'])
            ->when(($data['legal_entity_id'] ?? null) !== null, fn ($q) => $q->where('legal_entity_id', $data['legal_entity_id']), fn ($q) => $q->whereNull('legal_entity_id'))
            ->when($ignoreId !== null, fn ($q) => $q->whereKeyNot($ignoreId))
            ->exists();
    }

    /**
     * @return list<Authority>
     */
    private function authoritiesOfCompany(): array
    {
        $country = strtoupper((string) Tenant::query()->whereKey($this->tenant->getTenantId())->value('country'));

        return match ($country) {
            'CH', 'LI' => [Authority::UST_BFS_CH],
            'IT' => [Authority::ISTAT_IT],
            default => [Authority::UST_BFS_CH, Authority::ISTAT_IT],
        };
    }

    private function isRelevant(SurveyCode $survey): bool
    {
        return match ($survey) {
            SurveyCode::LSE_RSS, SurveyCode::BESTA, SurveyCode::ISTAT_VELA => $this->hasRows('hr_employees'),
            SurveyCode::HESTA => $this->hasRows('hosp_stays'),
            SurveyCode::ISTAT_FOI => $this->hasRows('invoices'),
            SurveyCode::ISTAT_DETT => $this->hasRows('pos_sales') || $this->hasRows('sales_orders'),
            SurveyCode::WS, SurveyCode::ISTAT_SCI_PMI => true,
        };
    }

    private function hasRows(string $table): bool
    {
        return Schema::hasTable($table) && DB::table($table)->where('tenant_id', $this->tenant->getTenantId())->exists();
    }
}
