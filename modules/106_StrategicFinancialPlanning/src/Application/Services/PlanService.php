<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\StrategicFinancialPlanning\Domain\Data\OpeningBalance;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\OpeningSource;
use Modules\StrategicFinancialPlanning\Domain\Enums\PlanStatus;
use Modules\StrategicFinancialPlanning\Domain\Services\CovenantEvaluator;
use Modules\StrategicFinancialPlanning\Models\CovenantThreshold;
use Modules\StrategicFinancialPlanning\Models\FinancialPlan;

/**
 * Plans: creation (jurisdiction detected from the company, opening balance imported from the ledger or entered by hand, preset
 * scenarios and default covenants seeded), updates, the opening balance and deletion.
 */
final readonly class PlanService
{
    public function __construct(
        private OpeningSnapshotImporter $importer,
        private ScenarioService $scenarios,
        private TenantContext $tenants,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, FinancialPlan>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = FinancialPlan::query()->withCount('scenarios')->orderByDesc('created_at');

        if (isset($filters['status']) && in_array($filters['status'], PlanStatus::values(), true)) {
            $query->where('status', $filters['status']);
        }

        return $query->paginate($perPage);
    }

    public function find(string $id): FinancialPlan
    {
        return FinancialPlan::query()->with(['scenarios.assumptions', 'headcountLines', 'capexItems', 'debtFacilities', 'covenantThresholds'])->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): FinancialPlan
    {
        $tenant = $this->tenants->getTenant();
        $jurisdiction = isset($data['jurisdiction'])
            ? Jurisdiction::from((string) $data['jurisdiction'])
            : (($tenant === null ? 'IT' : $tenant->country) === 'CH' ? Jurisdiction::CH_FER : Jurisdiction::IT_OIC);
        $start = isset($data['start_month'])
            ? CarbonImmutable::parse((string) $data['start_month'])->startOfMonth()
            : CarbonImmutable::now()->addMonthNoOverflow()->startOfMonth();
        $source = OpeningSource::from((string) ($data['opening_source'] ?? OpeningSource::MANUAL->value));
        $asOf = isset($data['opening_as_of']) ? CarbonImmutable::parse((string) $data['opening_as_of']) : $start->subDay();
        $amounts = $this->openingAmounts($source, (string) $this->tenants->getTenantId(), $asOf, (array) ($data['opening'] ?? []));

        return DB::transaction(function () use ($data, $jurisdiction, $start, $source, $asOf, $amounts, $tenant, $userId): FinancialPlan {
            $plan = FinancialPlan::query()->create([
                'name' => $data['name'],
                'description' => $data['description'] ?? null,
                'jurisdiction' => $jurisdiction,
                'currency' => $data['currency'] ?? ($jurisdiction === Jurisdiction::CH_FER ? 'CHF' : ($tenant === null ? 'EUR' : $tenant->default_currency)),
                'fx_chf_eur' => $data['fx_chf_eur'] ?? null,
                'horizon_months' => (int) ($data['horizon_months'] ?? 36),
                'start_month' => $start->toDateString(),
                'status' => PlanStatus::DRAFT,
                'opening_source' => $source,
                'opening_as_of' => $source === OpeningSource::LEDGER ? $asOf->toDateString() : null,
                'opening_snapshot' => $amounts,
                'created_by' => $userId,
                'updated_by' => $userId,
            ]);

            foreach (CovenantEvaluator::defaultThresholds() as $code => $spec) {
                CovenantThreshold::query()->create([
                    'plan_id' => $plan->id, 'code' => $code, 'comparator' => $spec['comparator'], 'threshold' => $spec['threshold'],
                    'warning_margin' => $spec['margin'], 'is_active' => true, 'created_by' => $userId, 'updated_by' => $userId,
                ]);
            }

            $this->scenarios->seedPresets($plan, $userId);

            return $this->find($plan->id);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): FinancialPlan
    {
        $plan = FinancialPlan::query()->findOrFail($id);
        $changes = array_intersect_key($data, array_flip(['name', 'description', 'jurisdiction', 'currency', 'fx_chf_eur', 'horizon_months', 'status']));

        if (isset($data['start_month'])) {
            $changes['start_month'] = CarbonImmutable::parse((string) $data['start_month'])->startOfMonth()->toDateString();
        }

        $plan->fill([...$changes, 'updated_by' => $userId])->save();

        return $this->find($plan->id);
    }

    /**
     * Replaces the opening balance (re-import from the ledger or manual entry) and rebases the run rate drivers of every scenario.
     *
     * @param  array<string, mixed>  $data
     */
    public function setOpening(string $id, array $data, ?string $userId): FinancialPlan
    {
        $plan = FinancialPlan::query()->findOrFail($id);
        $source = OpeningSource::from((string) ($data['opening_source'] ?? OpeningSource::MANUAL->value));
        $asOf = isset($data['opening_as_of']) ? CarbonImmutable::parse((string) $data['opening_as_of']) : $plan->start_month->toImmutable()->subDay();
        $amounts = $this->openingAmounts($source, (string) $this->tenants->getTenantId(), $asOf, (array) ($data['opening'] ?? []));

        DB::transaction(function () use ($plan, $source, $asOf, $amounts, $userId): void {
            $plan->fill([
                'opening_source' => $source,
                'opening_as_of' => $source === OpeningSource::LEDGER ? $asOf->toDateString() : null,
                'opening_snapshot' => $amounts,
                'updated_by' => $userId,
            ])->save();
            $this->scenarios->rebaseDerivedDrivers($plan, $userId);
        });

        return $this->find($plan->id);
    }

    public function delete(string $id): void
    {
        $plan = FinancialPlan::query()->findOrFail($id);

        DB::transaction(function () use ($plan): void {
            foreach ($plan->scenarios as $scenario) {
                $scenario->statements()->forceDelete();
                $scenario->assessments()->forceDelete();
                $scenario->assumptions()->forceDelete();
                $scenario->forceDelete();
            }

            $plan->headcountLines()->forceDelete();
            $plan->capexItems()->forceDelete();
            $plan->debtFacilities()->forceDelete();
            $plan->covenantThresholds()->forceDelete();
            $plan->forceDelete();
        });
    }

    /**
     * @param  array<string, mixed>  $manual
     * @return array<string, float>
     */
    private function openingAmounts(OpeningSource $source, string $tenantId, CarbonImmutable $asOf, array $manual): array
    {
        $amounts = $source === OpeningSource::LEDGER ? $this->importer->import($tenantId, $asOf) : $manual;

        if ($amounts === null) {
            throw ValidationException::withMessages(['opening_source' => __('strategic_financial_planning.errors.no_ledger_history')]);
        }

        if ($source === OpeningSource::MANUAL && $manual === []) {
            throw ValidationException::withMessages(['opening' => __('strategic_financial_planning.errors.opening_required')]);
        }

        return OpeningBalance::fromAmounts($amounts)->toAmounts();
    }
}
