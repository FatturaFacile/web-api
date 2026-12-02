<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\QualityInspection\Contracts\ErpGateway;
use Modules\QualityInspection\Domain\Enums\CheckType;
use Modules\QualityInspection\Domain\Enums\SamplingMethod;
use Modules\QualityInspection\Domain\Enums\TriggerStage;
use Modules\QualityInspection\Domain\Exceptions\QualityInspectionException;
use Modules\QualityInspection\Domain\Services\AqlSamplingPlan;
use Modules\QualityInspection\Models\QiCheckParameter;
use Modules\QualityInspection\Models\QiControlPlan;
use Modules\QualityInspection\Models\QiInspection;

/**
 * Control plans: creation with their parameters, versioning (a change that must stay traceable becomes a new version and the old
 * one is deactivated) and the lookup of the plans that apply to a product at a stage of the flow.
 */
final readonly class ControlPlanService
{
    public function __construct(private ErpGateway $erp, private QiLedger $ledger) {}

    /**
     * @param  array<string, mixed>  $filters  stage, product_id, product_category_id, active, q
     * @return LengthAwarePaginator<int, QiControlPlan>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return QiControlPlan::query()
            ->with('parameters')
            ->when(isset($filters['stage']), static fn ($query) => $query->where('trigger_stage', (string) $filters['stage']))
            ->when(isset($filters['product_id']), static fn ($query) => $query->where('product_id', (string) $filters['product_id']))
            ->when(isset($filters['product_category_id']), static fn ($query) => $query->where('product_category_id', (string) $filters['product_category_id']))
            ->when(isset($filters['active']), static fn ($query) => $query->where('is_active', filter_var($filters['active'], FILTER_VALIDATE_BOOLEAN)))
            ->when(isset($filters['q']) && $filters['q'] !== '', static function ($query) use ($filters): void {
                $needle = '%'.mb_strtolower((string) $filters['q']).'%';
                $query->where(static fn ($inner) => $inner->whereRaw('LOWER(code) LIKE ?', [$needle])->orWhereRaw('LOWER(name) LIKE ?', [$needle]));
            })
            ->orderBy('code')
            ->orderByDesc('version')
            ->paginate($perPage);
    }

    public function find(string $id): QiControlPlan
    {
        return QiControlPlan::query()->with('parameters')->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): QiControlPlan
    {
        $this->assertConsistent($data);

        return DB::transaction(function () use ($data): QiControlPlan {
            if (QiControlPlan::query()->where('code', $data['code'])->exists()) {
                throw QualityInspectionException::because('plan_code_taken');
            }

            $plan = QiControlPlan::create($this->planAttributes($data) + ['version' => 1]);
            $this->replaceParameters($plan, $data['parameters'] ?? []);
            $this->ledger->record('QI_CONTROL_PLAN_CREATED', $plan, ['code' => $plan->code, 'stage' => $plan->trigger_stage]);

            return $plan->load('parameters');
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(QiControlPlan $plan, array $data): QiControlPlan
    {
        $merged = array_merge($plan->only(['trigger_stage', 'sampling_method', 'sampling_every_n', 'aql', 'inspection_level', 'product_id', 'product_category_id']), $data);
        $this->assertConsistent($merged);

        return DB::transaction(function () use ($plan, $data): QiControlPlan {
            $plan->update($this->planAttributes($data, $plan));

            if (array_key_exists('parameters', $data)) {
                $this->assertParametersEditable($plan);
                $this->replaceParameters($plan, $data['parameters'] ?? []);
            }

            $this->ledger->record('QI_CONTROL_PLAN_UPDATED', $plan, ['version' => $plan->version]);

            return $plan->load('parameters');
        });
    }

    /**
     * Copies the plan into the next version (parameters included) and deactivates the previous one: the inspections already run keep
     * pointing at the version they were executed with.
     */
    public function newVersion(QiControlPlan $plan): QiControlPlan
    {
        return DB::transaction(function () use ($plan): QiControlPlan {
            $latest = (int) QiControlPlan::query()->where('code', $plan->code)->max('version');
            $copy = QiControlPlan::create(array_merge($plan->only([
                'code', 'name', 'product_id', 'product_category_id', 'trigger_stage', 'sampling_method', 'sampling_every_n', 'aql', 'inspection_level',
                'is_mandatory', 'instructions',
            ]), ['version' => $latest + 1, 'is_active' => true]));

            $copy->setRelation('parameters', collect());
            $this->replaceParameters($copy, $plan->parameters->map(static fn (QiCheckParameter $parameter): array => $parameter->only([
                'sequence', 'name', 'check_type', 'nominal_value', 'lower_limit', 'upper_limit', 'unit', 'is_critical', 'instrument_type',
            ]))->all());

            QiControlPlan::query()->where('code', $plan->code)->where('version', '<', $copy->version)->update(['is_active' => false]);
            $this->ledger->record('QI_CONTROL_PLAN_VERSIONED', $copy, ['code' => $copy->code, 'version' => $copy->version]);

            return $copy->load('parameters');
        });
    }

    public function delete(QiControlPlan $plan): void
    {
        if (QiInspection::query()->where('control_plan_id', $plan->id)->exists()) {
            throw QualityInspectionException::because('plan_in_use');
        }

        DB::transaction(function () use ($plan): void {
            QiCheckParameter::query()->where('control_plan_id', $plan->id)->delete();
            $plan->delete();
        });
    }

    /**
     * The active plans that apply to a product at a stage: the plans of the product itself, otherwise those of its category.
     *
     * @return Collection<int, QiControlPlan>
     */
    public function applicable(TriggerStage $stage, ?string $productId): Collection
    {
        $candidates = QiControlPlan::query()
            ->with('parameters')
            ->where('trigger_stage', $stage->value)
            ->where('is_active', true)
            ->get();

        $categoryId = $productId === null ? null : $this->erp->productCategoryId($productId);

        $own = $candidates->filter(static fn (QiControlPlan $plan): bool => $productId !== null && $plan->product_id === $productId);

        if ($own->isNotEmpty()) {
            return $own->values();
        }

        return $candidates->filter(static fn (QiControlPlan $plan): bool => $plan->product_id === null
            && $plan->product_category_id !== null && $plan->product_category_id === $categoryId)->values();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertConsistent(array $data): void
    {
        $method = (string) ($data['sampling_method'] ?? '');

        if ($method === SamplingMethod::PERIODIC_EVERY_N->value && (int) ($data['sampling_every_n'] ?? 0) < 1) {
            throw QualityInspectionException::because('sampling_every_n_required');
        }

        if ($method === SamplingMethod::ISO2859_AQL->value) {
            $aql = isset($data['aql']) ? (float) $data['aql'] : null;

            if ($aql === null || ! in_array(round($aql, 3), array_map(static fn (float $value): float => round($value, 3), AqlSamplingPlan::AqlSeries), true)) {
                throw QualityInspectionException::because('aql_invalid');
            }
        }

        if (($data['product_id'] ?? null) === null && ($data['product_category_id'] ?? null) === null) {
            throw QualityInspectionException::because('plan_scope_required');
        }
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function planAttributes(array $data, ?QiControlPlan $current = null): array
    {
        $attributes = array_intersect_key($data, array_flip([
            'code', 'name', 'product_id', 'product_category_id', 'trigger_stage', 'sampling_method', 'sampling_every_n', 'aql', 'inspection_level',
            'is_active', 'is_mandatory', 'instructions',
        ]));

        if ($current !== null) {
            unset($attributes['code']);
        }

        $method = (string) ($attributes['sampling_method'] ?? ($current instanceof QiControlPlan ? $current->sampling_method : ''));

        if ($method !== SamplingMethod::PERIODIC_EVERY_N->value) {
            $attributes['sampling_every_n'] = null;
        }

        if ($method !== SamplingMethod::ISO2859_AQL->value) {
            $attributes['aql'] = null;
        }

        return $attributes;
    }

    private function assertParametersEditable(QiControlPlan $plan): void
    {
        if (QiInspection::query()->where('control_plan_id', $plan->id)->exists()) {
            throw QualityInspectionException::because('plan_parameters_locked');
        }
    }

    /**
     * @param  iterable<int, array<string, mixed>>  $parameters
     */
    private function replaceParameters(QiControlPlan $plan, iterable $parameters): void
    {
        QiCheckParameter::query()->where('control_plan_id', $plan->id)->delete();
        $sequence = 0;

        foreach ($parameters as $parameter) {
            $sequence++;
            $type = CheckType::from((string) $parameter['check_type']);
            $quantitative = $type === CheckType::QUANTITATIVE_MEASUREMENT;
            $lower = $quantitative && isset($parameter['lower_limit']) ? (float) $parameter['lower_limit'] : null;
            $upper = $quantitative && isset($parameter['upper_limit']) ? (float) $parameter['upper_limit'] : null;

            if ($lower !== null && $upper !== null && $lower > $upper) {
                throw QualityInspectionException::because('tolerance_limits_inverted');
            }

            QiCheckParameter::create([
                'control_plan_id' => $plan->id,
                'tenant_id' => $plan->tenant_id,
                'sequence' => (int) ($parameter['sequence'] ?? $sequence),
                'name' => $parameter['name'],
                'check_type' => $type->value,
                'nominal_value' => $quantitative ? ($parameter['nominal_value'] ?? null) : null,
                'lower_limit' => $lower,
                'upper_limit' => $upper,
                'unit' => $quantitative ? ($parameter['unit'] ?? null) : null,
                'is_critical' => (bool) ($parameter['is_critical'] ?? false),
                'instrument_type' => $parameter['instrument_type'] ?? null,
            ]);
        }
    }
}
