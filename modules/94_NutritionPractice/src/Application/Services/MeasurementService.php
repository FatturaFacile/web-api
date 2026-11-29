<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\NutritionPractice\Domain\Enums\VisitType;
use Modules\NutritionPractice\Domain\Exceptions\NutritionException;
use Modules\NutritionPractice\Domain\Services\AnthropometryCalculator;
use Modules\NutritionPractice\Domain\Services\MeasurementDerivation;
use Modules\NutritionPractice\Models\BiaMeasurement;
use Modules\NutritionPractice\Models\NutritionRecord;

/**
 * Anthropometric and BIA visits: the derived values come from the clinical engine at save time (BMI, ratios, skinfold body fat, phase angle, water
 * compartments, three resting metabolic rates, TDEE). A visit linked to a care package consumes one of its visits. Trend series and visit-to-visit
 * comparison feed the charts and the patient report.
 */
final class MeasurementService
{
    /** Typed columns of a measurement (the derived ones are computed). */
    private const array INPUT = [
        'care_package_id', 'visit_type', 'measured_at', 'weight_kg', 'height_cm', 'waist_cm', 'hip_cm', 'neck_cm', 'arm_circumference_cm', 'thigh_circumference_cm', 'skinfolds',
        'resistance_rz_ohm', 'reactance_xc_ohm', 'frequency_khz', 'fat_mass_kg', 'fat_mass_pct', 'fat_free_mass_kg', 'fat_free_mass_pct', 'skeletal_muscle_mass_kg',
        'tbw_liters', 'tbw_pct', 'ecw_liters', 'ecw_pct', 'icw_liters', 'icw_pct', 'ecw_tbw_ratio', 'phase_angle_deg', 'bcm_kg', 'practitioner_notes',
    ];

    /** Columns compared between two visits. */
    private const array COMPARED = [
        'weight_kg', 'bmi', 'waist_cm', 'hip_cm', 'whr', 'fat_mass_pct', 'fat_free_mass_kg', 'tbw_liters', 'ecw_liters', 'ecw_tbw_ratio', 'phase_angle_deg',
        'bmr_mifflin_kcal', 'bmr_katch_mcardle_kcal', 'tdee_kcal',
    ];

    /** Columns of the trend series. */
    private const array TREND = [
        'weight_kg', 'bmi', 'waist_cm', 'hip_cm', 'whr', 'fat_mass_kg', 'fat_mass_pct', 'fat_free_mass_kg', 'skeletal_muscle_mass_kg', 'tbw_liters', 'ecw_liters', 'icw_liters',
        'ecw_tbw_ratio', 'phase_angle_deg', 'phase_angle_percentile', 'tdee_kcal',
    ];

    public function __construct(
        private readonly RecordService $records,
        private readonly PackageService $packages,
        private readonly MeasurementDerivation $derivation,
        private readonly AnthropometryCalculator $calculator,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  from, to, visit_type
     * @return LengthAwarePaginator<int, BiaMeasurement>
     */
    public function paginate(string $recordId, array $filters, int $perPage): LengthAwarePaginator
    {
        $this->records->find($recordId);
        $query = BiaMeasurement::query()->where('nutrition_record_id', $recordId)->orderByDesc('measured_at');

        if (! empty($filters['visit_type'])) {
            $query->where('visit_type', (string) $filters['visit_type']);
        }

        if (! empty($filters['from'])) {
            $query->whereDate('measured_at', '>=', (string) $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->whereDate('measured_at', '<=', (string) $filters['to']);
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws NutritionException measurement_not_found
     */
    public function find(string $id): BiaMeasurement
    {
        return BiaMeasurement::query()->find($id) ?? throw NutritionException::because('measurement_not_found', [], 404);
    }

    /**
     * The live calculation of the form: nothing is saved.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     *
     * @throws NutritionException record_not_found
     */
    public function preview(string $recordId, array $data): array
    {
        $record = $this->records->find($recordId);

        return $this->compute($record, $data);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws NutritionException record_not_found, package_not_found, package_closed, package_expired, package_exhausted, package_other_patient
     */
    public function create(string $recordId, array $data, ?string $userId): BiaMeasurement
    {
        return DB::transaction(function () use ($recordId, $data, $userId): BiaMeasurement {
            $record = $this->records->find($recordId);
            $values = $this->compute($record, $data);
            $visitAt = CarbonImmutable::parse((string) $values['measured_at']);
            $visitType = $data['visit_type'] ?? (BiaMeasurement::query()->where('nutrition_record_id', $record->id)->exists() ? VisitType::FOLLOW_UP->value : VisitType::INITIAL->value);

            $packageId = isset($data['care_package_id']) ? (string) $data['care_package_id'] : null;

            if ($packageId !== null) {
                $this->packages->consumeVisit($packageId, (string) $record->id, $visitAt, isset($data['next_visit_date']) ? (string) $data['next_visit_date'] : null);
            }

            return BiaMeasurement::query()->create($values + [
                'tenant_id' => (string) $record->tenant_id,
                'nutrition_record_id' => (string) $record->id,
                'care_package_id' => $packageId,
                'visit_type' => $visitType,
                'created_by' => $userId,
            ]);
        });
    }

    /**
     * Deleting a visit gives back the package visit it consumed.
     *
     * @throws NutritionException measurement_not_found
     */
    public function delete(string $id): void
    {
        DB::transaction(function () use ($id): void {
            $measurement = $this->find($id);

            if ($measurement->care_package_id !== null) {
                $this->packages->releaseVisit((string) $measurement->care_package_id);
            }

            $measurement->delete();
        });
    }

    /**
     * Series of the charts (oldest first): weight and BMI, fat and fat free mass, body water, phase angle.
     *
     * @return array{points: list<array<string, mixed>>}
     *
     * @throws NutritionException record_not_found
     */
    public function trend(string $recordId, int $limit = 60): array
    {
        $this->records->find($recordId);
        $rows = BiaMeasurement::query()->where('nutrition_record_id', $recordId)->orderByDesc('measured_at')->limit($limit)->get()->reverse()->values();

        return ['points' => $rows->map(static function (BiaMeasurement $row): array {
            $point = ['id' => (string) $row->id, 'measured_at' => $row->measured_at->toIso8601String(), 'visit_type' => $row->visit_type->value];

            foreach (self::TREND as $column) {
                $point[$column] = $row->getAttribute($column) === null ? null : (float) $row->getAttribute($column);
            }

            return $point;
        })->all()];
    }

    /**
     * Visit-to-visit comparison; by default the latest visit against the one before.
     *
     * @return array{current: array<string, mixed>|null, previous: array<string, mixed>|null, metrics: array<string, array{current: float|null, previous: float|null, delta: float|null, delta_pct: float|null}>}
     *
     * @throws NutritionException record_not_found, measurement_not_found
     */
    public function compare(string $recordId, ?string $currentId = null, ?string $previousId = null): array
    {
        $this->records->find($recordId);
        $base = BiaMeasurement::query()->where('nutrition_record_id', $recordId);

        $current = $currentId !== null
            ? (clone $base)->whereKey($currentId)->first() ?? throw NutritionException::because('measurement_not_found', [], 404)
            : (clone $base)->orderByDesc('measured_at')->first();

        $previous = null;

        if ($previousId !== null) {
            $previous = (clone $base)->whereKey($previousId)->first() ?? throw NutritionException::because('measurement_not_found', [], 404);
        } elseif ($current !== null) {
            $previous = (clone $base)->where('measured_at', '<', $current->measured_at)->orderByDesc('measured_at')->first();
        }

        $metrics = [];

        foreach (self::COMPARED as $column) {
            $now = $current?->getAttribute($column) === null ? null : (float) $current->getAttribute($column);
            $before = $previous?->getAttribute($column) === null ? null : (float) $previous->getAttribute($column);
            $delta = $now !== null && $before !== null ? round($now - $before, 3) : null;
            $metrics[$column] = ['current' => $now, 'previous' => $before, 'delta' => $delta, 'delta_pct' => $delta !== null && $before !== 0.0 ? round($delta / $before * 100, 2) : null];
        }

        return [
            'current' => $current === null ? null : ['id' => (string) $current->id, 'measured_at' => $current->measured_at->toIso8601String()],
            'previous' => $previous === null ? null : ['id' => (string) $previous->id, 'measured_at' => $previous->measured_at->toIso8601String()],
            'metrics' => $metrics,
        ];
    }

    /**
     * Typed values completed by the engine, ready to be stored.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function compute(NutritionRecord $record, array $data): array
    {
        $typed = Arr::only($data, self::INPUT);
        $measuredAt = CarbonImmutable::parse((string) ($typed['measured_at'] ?? now()->toIso8601String()));
        $typed['measured_at'] = $measuredAt->toDateTimeString();
        $typed['height_cm'] ??= (float) $record->height_cm;
        $typed['frequency_khz'] ??= 50;
        $age = $this->calculator->ageOn($record->birth_date->toDateString(), $measuredAt->toDateString());

        $derived = $this->derivation->derive(
            $typed,
            $record->biological_sex,
            $age,
            (float) $record->activity_level_pal,
            (array) config('nutrition_practice.clinical.ecw_tbw'),
        );

        unset($typed['care_package_id'], $typed['visit_type']);

        return array_merge($typed, $derived);
    }
}
