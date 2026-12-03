<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\AssetManagement\Models\AssetMeterReading;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\AssetManagement\Models\MaintenancePlan;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;
use Modules\AssetManagement\Services\MaintenanceManagementService;
use Modules\QualityMaintenance\Models\PlanExtension;
use Modules\QualityMaintenance\Services\Concerns\ScopedToTenant;
use Modules\QualityMaintenance\Services\Views\MaintenancePlanView;

/**
 * Maintenance plans of the plants. The base plan (asset module) holds the scheduling data the existing engine uses (frequency in days, meter interval, next
 * due date and meter, checklist); the extension holds the calendar recurrence (unit and interval, converted into frequency_days: daily 1, weekly 7, monthly
 * 30, quarterly 90, yearly 365 days times the interval, custom = the interval in days), safety instructions, lockout/tagout, required skills and strategy.
 * Both are written in one transaction. The checklist items are {title, required, sort}.
 */
final readonly class MaintenancePlanService
{
    use ScopedToTenant;

    private const array UnitDays = ['daily' => 1, 'weekly' => 7, 'monthly' => 30, 'quarterly' => 90, 'yearly' => 365, 'custom' => 1];

    public function __construct(
        private MaintenanceManagementService $maintenance,
        private WorkOrderService $workOrders,
        private QmcDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = MaintenancePlan::query()->whereNotNull('asset_id');

        if (! empty($filters['asset_id'])) {
            $query->where('asset_id', $filters['asset_id']);
        }

        if (array_key_exists('is_active', $filters) && $filters['is_active'] !== null && $filters['is_active'] !== '') {
            $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN));
        }

        if (! empty($filters['strategy'])) {
            $strategy = (string) $filters['strategy'];
            $matching = PlanExtension::query()->select('plan_id')->where('strategy', $strategy);
            $query->where(static function ($inner) use ($matching, $strategy): void {
                $inner->whereIn('id', $matching);

                if ($strategy === 'preventive') {
                    $inner->orWhereNotIn('id', PlanExtension::query()->select('plan_id'));
                }
            });
        }

        if (! empty($filters['due'])) {
            $query->whereDate('next_due_date', '<=', now()->toDateString());
        }

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(name) LIKE ?', [$term])->orWhereRaw('LOWER(plan_code) LIKE ?', [$term]));
        }

        $page = $query->orderBy('next_due_date')->orderBy('plan_code')->paginate($perPage);
        $page->setCollection($page->getCollection()->map(fn (MaintenancePlan $plan): MaintenancePlanView => $this->view($plan)));

        return $page;
    }

    public function show(string $id): MaintenancePlanView
    {
        return $this->view(MaintenancePlan::query()->findOrFail($id));
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $actorId): MaintenancePlanView
    {
        $tenantId = $this->tenantId();

        return DB::transaction(function () use ($data, $actorId, $tenantId): MaintenancePlanView {
            FixedAsset::query()->findOrFail($data['asset_id']);
            $strategy = $data['strategy'] ?? 'preventive';
            $unit = $data['recurrence_unit'] ?? 'monthly';
            $interval = (int) ($data['recurrence_interval'] ?? 1);

            $plan = $this->maintenance->createMaintenancePlan(array_filter([
                'tenant_id' => $tenantId,
                'plan_code' => $data['plan_code'] ?? null,
                'asset_id' => $data['asset_id'],
                'name' => $data['name'],
                'maintenance_type' => $data['maintenance_type'] ?? ($strategy === 'predictive' ? 'predictive' : 'preventive'),
                'trigger_type' => $data['trigger_type'] ?? 'time',
                'meter_code' => $data['meter_code'] ?? null,
                'meter_interval_units' => $data['meter_interval_units'] ?? null,
                'frequency_days' => $this->frequencyDays($unit, $interval),
                'lead_time_days' => $data['lead_time_days'] ?? 0,
                'estimated_duration_hours' => $data['estimated_duration_hours'] ?? null,
                'estimated_cost' => $data['estimated_cost'] ?? null,
                'next_due_date' => $data['next_due_date'] ?? null,
                'checklist' => $this->checklist($data['checklist'] ?? []),
            ], static fn (mixed $value): bool => $value !== null), $actorId);

            PlanExtension::create([
                'tenant_id' => $tenantId,
                'plan_id' => $plan->id,
                'recurrence_unit' => $unit,
                'recurrence_interval' => $interval,
                'safety_instructions' => $data['safety_instructions'] ?? null,
                'loto_required' => (bool) ($data['loto_required'] ?? false),
                'required_skills' => array_values($data['required_skills'] ?? []),
                'strategy' => $strategy,
            ]);

            return $this->view($plan);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $actorId): MaintenancePlanView
    {
        return DB::transaction(function () use ($id, $data, $actorId): MaintenancePlanView {
            $plan = MaintenancePlan::query()->findOrFail($id);
            $extension = PlanExtension::query()->where('plan_id', $plan->id)->first() ?? new PlanExtension([
                'tenant_id' => $this->tenantId(), 'plan_id' => $plan->id, 'recurrence_unit' => 'custom', 'recurrence_interval' => max(1, (int) $plan->frequency_days), 'strategy' => 'preventive',
            ]);

            $extension->fill(array_intersect_key($data, array_flip(['recurrence_unit', 'recurrence_interval', 'safety_instructions', 'loto_required', 'strategy'])));

            if (array_key_exists('required_skills', $data)) {
                $extension->required_skills = array_values($data['required_skills'] ?? []);
            }

            $base = array_intersect_key($data, array_flip(['name', 'trigger_type', 'meter_code', 'meter_interval_units', 'lead_time_days', 'estimated_duration_hours', 'estimated_cost', 'next_due_date', 'is_active', 'maintenance_type']));

            if (isset($data['recurrence_unit']) || isset($data['recurrence_interval'])) {
                $base['frequency_days'] = $this->frequencyDays((string) $extension->recurrence_unit, (int) $extension->recurrence_interval);
            }

            if (array_key_exists('checklist', $data)) {
                $base['checklist'] = $this->checklist($data['checklist'] ?? []);
            }

            if (isset($data['strategy']) && ! isset($data['maintenance_type'])) {
                $base['maintenance_type'] = $data['strategy'] === 'predictive' ? 'predictive' : 'preventive';
            }

            $plan = $this->maintenance->updateMaintenancePlan($plan, $base, $actorId);
            $extension->save();

            return $this->view($plan);
        });
    }

    /**
     * Opens the work order of a plan by hand (it refuses when the plan already has an open one).
     *
     * @param  array<string, mixed>  $data
     */
    public function generateWorkOrder(string $id, array $data, ?string $actorId): string
    {
        $plan = MaintenancePlan::query()->findOrFail($id);

        if (! $plan->is_active) {
            throw $this->dictionary->invalid('plan', 'plan_inactive');
        }

        return (string) $this->workOrders->generateFromPlan($plan, $data['scheduled_date'] ?? null, $actorId)->id;
    }

    public function view(MaintenancePlan $plan): MaintenancePlanView
    {
        $meter = $plan->meter_code !== null && $plan->asset_id !== null
            ? AssetMeterReading::query()->where('asset_id', $plan->asset_id)->where('meter_code', $plan->meter_code)->max('reading_value')
            : null;

        return new MaintenancePlanView(
            $plan,
            PlanExtension::query()->where('plan_id', $plan->id)->first(),
            $plan->asset_id !== null ? FixedAsset::query()->find($plan->asset_id, ['id', 'asset_number', 'name']) : null,
            $meter !== null ? (string) $meter : null,
            MaintenanceWorkOrder::query()->where('plan_id', $plan->id)->whereIn('status', MaintenanceManagementService::OpenStatuses)->exists(),
        );
    }

    public function frequencyDays(string $unit, int $interval): int
    {
        $interval = max(1, $interval);

        return $unit === 'custom' ? $interval : self::UnitDays[$unit] * $interval;
    }

    /**
     * @param  list<array<string, mixed>>  $items
     * @return list<array{title: string, required: bool, sort: int}>
     */
    private function checklist(array $items): array
    {
        $normalized = [];

        foreach ($items as $index => $item) {
            $normalized[] = ['title' => (string) $item['title'], 'required' => (bool) ($item['required'] ?? true), 'sort' => (int) ($item['sort'] ?? $index)];
        }

        return $normalized;
    }
}
