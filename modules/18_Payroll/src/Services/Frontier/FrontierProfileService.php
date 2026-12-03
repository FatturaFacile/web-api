<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

use Illuminate\Support\Collection;
use Modules\HumanResources\Models\Employee;
use Modules\Payroll\Models\PayrollEmployeeProfile;
use Modules\Payroll\Models\PayrollFrontierMunicipality;
use Modules\Payroll\Models\PayrollFrontierYear;

/**
 * The frontier fiscal profile of an employee: the stored data of the payroll profile, the municipality of residence against
 * the 20 km zone, and the automatic classification with its anomalies.
 */
final class FrontierProfileService
{
    /** @var array<string, string> Profile columns the frontier profile writes, by request key. */
    private const array Writable = [
        'regime' => 'frontier_regime',
        'status_valid_from' => 'frontier_status_valid_from',
        'continuous_employment_since' => 'frontier_continuous_since',
        'employment_interrupted' => 'frontier_employment_interrupted',
        'residence_municipality_istat' => 'frontier_municipality_istat',
        'returns_daily' => 'frontier_returns_daily',
        'work_canton' => 'work_canton',
        'swiss_permit_type' => 'swiss_permit_type',
        'apply_80_percent_basis' => 'frontier_apply_80_percent_basis',
    ];

    public function __construct(
        private readonly FrontierRulesResolver $rules,
        private readonly FrontierWorkerClassificationService $classifier,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function show(Employee $employee, int $year): array
    {
        $profile = PayrollEmployeeProfile::query()->where('employee_id', $employee->id)->first();

        return $this->present($employee, $profile, $year);
    }

    /**
     * @param  array<string, mixed>  $data  Validated request data.
     * @return array<string, mixed>
     */
    public function update(Employee $employee, array $data, int $year): array
    {
        $profile = PayrollEmployeeProfile::query()->firstOrNew(['employee_id' => $employee->id]);

        foreach (self::Writable as $key => $column) {
            if (array_key_exists($key, $data)) {
                $profile->{$column} = $data[$key];
            }
        }

        if (array_key_exists('residence_municipality_istat', $data)) {
            $municipality = $this->municipality($data['residence_municipality_istat']);
            $profile->frontier_commune_in_zone = $municipality?->in_border_zone;
        }

        $profile->save();

        return $this->present($employee, $profile, $year);
    }

    /**
     * Classification of a profile, with the nights away of the year.
     */
    public function classify(PayrollEmployeeProfile $profile, int $year, ?FrontierRules $rules = null): FrontierClassification
    {
        $nights = (int) (PayrollFrontierYear::query()->where('employee_id', $profile->employee_id)->where('year', $year)->value('nights_away') ?? 0);

        return $this->classifyWith($profile, $nights, $rules ?? $this->rules->forYear($year));
    }

    public function classifyWith(PayrollEmployeeProfile $profile, int $nightsAway, FrontierRules $rules): FrontierClassification
    {
        $municipality = $this->municipality($profile->frontier_municipality_istat);

        return $this->classifier->classify(new EligibilityInput(
            residenceCountry: $profile->residence_country,
            workCanton: $profile->work_canton,
            permitType: $profile->swiss_permit_type,
            returnsDaily: $profile->frontier_returns_daily,
            nightsAway: $nightsAway,
            municipalityInZone: $municipality?->in_border_zone ?? $profile->frontier_commune_in_zone,
            statusValidFrom: $profile->frontier_status_valid_from?->format('Y-m-d'),
            continuousSince: $profile->frontier_continuous_since?->format('Y-m-d'),
            employmentInterrupted: (bool) $profile->frontier_employment_interrupted,
            storedRegime: $profile->frontier_regime === null ? null : FrontierRegime::from($profile->frontier_regime),
            tariffLetter: $profile->withholding_tax_code === null ? null : strtoupper(substr((string) $profile->withholding_tax_code, 0, 1)),
        ), $rules);
    }

    public function municipality(?string $istat): ?PayrollFrontierMunicipality
    {
        if ($istat === null || $istat === '') {
            return null;
        }

        return PayrollFrontierMunicipality::query()->where('istat_code', $istat)->orderByRaw('tenant_id IS NULL')->first();
    }

    /**
     * @return Collection<int, PayrollFrontierMunicipality>
     */
    public function municipalities(?string $search): Collection
    {
        return PayrollFrontierMunicipality::query()
            ->when($search !== null && $search !== '', static function ($query) use ($search): void {
                $term = '%'.mb_strtolower((string) $search).'%';
                $query->where(static function ($inner) use ($term): void {
                    $inner->whereRaw('LOWER(name) LIKE ?', [$term])->orWhere('istat_code', 'like', $term);
                });
            })
            ->orderBy('name')
            ->limit(200)
            ->get();
    }

    /**
     * Adds or updates a municipality of the company; the generic rows are never changed.
     *
     * @param  array<string, mixed>  $data
     */
    public function saveMunicipality(array $data): PayrollFrontierMunicipality
    {
        $row = PayrollFrontierMunicipality::query()->whereNotNull('tenant_id')->where('istat_code', $data['istat_code'])->first()
            ?? new PayrollFrontierMunicipality(['istat_code' => $data['istat_code']]);
        $row->fill([
            'name' => $data['name'],
            'province' => $data['province'] ?? null,
            'distance_km' => $data['distance_km'] ?? null,
            'in_border_zone' => $data['in_border_zone'] ?? true,
            'verified' => false,
            'source' => 'company',
        ]);
        $row->save();

        return $row;
    }

    /**
     * @return array<string, mixed>
     */
    private function present(Employee $employee, ?PayrollEmployeeProfile $profile, int $year): array
    {
        $profile ??= new PayrollEmployeeProfile(['employee_id' => $employee->id]);
        $municipality = $this->municipality($profile->frontier_municipality_istat);
        $classification = $this->classify($profile, $year);

        return [
            'employee_id' => (string) $employee->id,
            'employee_name' => (string) $employee->full_name,
            'work_canton' => $profile->work_canton,
            'residence_country' => $profile->residence_country,
            'residence_municipality_istat' => $profile->frontier_municipality_istat,
            'municipality' => $municipality === null ? null : [
                'istat_code' => $municipality->istat_code,
                'name' => $municipality->name,
                'province' => $municipality->province,
                'distance_km' => $municipality->distance_km === null ? null : (float) $municipality->distance_km,
                'in_border_zone' => $municipality->in_border_zone,
            ],
            'permit_type' => $profile->swiss_permit_type,
            'permit_valid_until' => $profile->swiss_permit_valid_until?->format('Y-m-d'),
            'returns_daily' => $profile->frontier_returns_daily,
            'regime' => $profile->frontier_regime,
            'status_valid_from' => $profile->frontier_status_valid_from?->format('Y-m-d'),
            'continuous_employment_since' => $profile->frontier_continuous_since?->format('Y-m-d'),
            'withholding_tax_code' => $profile->withholding_tax_code,
            'apply_80_percent_basis' => (bool) $profile->frontier_apply_80_percent_basis,
            'eligibility' => $classification->toArray(),
        ];
    }
}
