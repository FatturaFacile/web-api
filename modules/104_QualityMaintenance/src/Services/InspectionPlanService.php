<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\Quality\Services\QualityLedger;
use Modules\QualityMaintenance\Models\Inspection;
use Modules\QualityMaintenance\Models\InspectionPlan;
use Modules\QualityMaintenance\Models\InspectionPlanItem;
use Modules\QualityMaintenance\Services\Concerns\ScopedToTenant;

/**
 * Life of an inspection plan: draft, active (the revision used to start inspections) and obsolete. An active plan that already has inspections is never
 * edited: a new revision is issued instead, which clones the characteristics, becomes active and obsoletes the previous revision.
 */
final readonly class InspectionPlanService
{
    use ScopedToTenant;

    public function __construct(private QualityLedger $ledger, private QmcDictionary $dictionary) {}

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = InspectionPlan::query()->withCount('items');

        foreach (['status', 'scope', 'item_id', 'sampling_method'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, $filters[$column]);
            }
        }

        if (array_key_exists('is_active', $filters) && $filters['is_active'] !== null && $filters['is_active'] !== '') {
            $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN));
        }

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(code) LIKE ?', [$term])->orWhereRaw('LOWER(name) LIKE ?', [$term]));
        }

        return $query->orderBy('code')->orderByDesc('revision')->paginate($perPage);
    }

    public function find(string $id): InspectionPlan
    {
        return InspectionPlan::query()->with('items')->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $actorId): InspectionPlan
    {
        return DB::transaction(function () use ($data, $actorId): InspectionPlan {
            $plan = InspectionPlan::create($this->planAttributes($data, true) + [
                'tenant_id' => $this->tenantId(),
                'revision' => 1,
                'status' => 'draft',
                'created_by' => $this->uuidOrNull($actorId),
            ]);
            $this->syncItems($plan, $data['items'] ?? []);
            $this->ledger->record('QMC_INSPECTION_PLAN_CREATED', $plan, ['code' => $plan->code, 'revision' => $plan->revision]);

            return $plan->load('items');
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(InspectionPlan $plan, array $data): InspectionPlan
    {
        return DB::transaction(function () use ($plan, $data): InspectionPlan {
            $locked = InspectionPlan::query()->whereKey($plan->id)->lockForUpdate()->firstOrFail();
            $this->assertEditable($locked);

            $locked->update($this->planAttributes($data));

            if (array_key_exists('items', $data)) {
                $this->syncItems($locked, $data['items'] ?? []);
            }

            return $locked->load('items');
        });
    }

    public function activate(InspectionPlan $plan): InspectionPlan
    {
        return DB::transaction(function () use ($plan): InspectionPlan {
            $locked = InspectionPlan::query()->whereKey($plan->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== 'draft') {
                throw $this->dictionary->invalid('status', 'plan_not_draft', ['status' => $locked->status]);
            }

            if (! InspectionPlanItem::query()->where('plan_id', $locked->id)->exists()) {
                throw $this->dictionary->invalid('items', 'plan_without_items');
            }

            InspectionPlan::query()->where('code', $locked->code)->where('status', 'active')->update(['status' => 'obsolete']);
            $locked->update(['status' => 'active']);
            $this->ledger->record('QMC_INSPECTION_PLAN_ACTIVATED', $locked, ['code' => $locked->code, 'revision' => $locked->revision]);

            return $locked->load('items');
        });
    }

    /**
     * Issues revision N+1: the clone (with the optional changes) becomes active and the previous revision becomes obsolete.
     *
     * @param  array<string, mixed>  $changes
     */
    public function newRevision(InspectionPlan $plan, array $changes, ?string $actorId): InspectionPlan
    {
        return DB::transaction(function () use ($plan, $changes, $actorId): InspectionPlan {
            $locked = InspectionPlan::query()->whereKey($plan->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== 'active') {
                throw $this->dictionary->invalid('status', 'plan_not_active', ['status' => $locked->status]);
            }

            $latest = (int) InspectionPlan::query()->where('code', $locked->code)->max('revision');
            $items = array_key_exists('items', $changes)
                ? $changes['items']
                : InspectionPlanItem::query()->where('plan_id', $locked->id)->orderBy('sort_order')->get()->map(static fn (InspectionPlanItem $item): array => $item->only([
                    'characteristic_code', 'name', 'inspection_type', 'unit', 'nominal', 'lsl', 'usl', 'warning_margin_pct', 'severity', 'instrument_type', 'is_mandatory', 'sort_order', 'max_defects', 'notes',
                ]))->all();

            $base = $locked->only(['name', 'scope', 'item_id', 'item_category', 'production_order_id', 'production_order_reference', 'standards', 'sampling_method', 'aql_level', 'sample_size', 'description', 'is_active']);

            $revision = InspectionPlan::create(array_merge($base, $this->planAttributes($changes), [
                'tenant_id' => $this->tenantId(),
                'code' => $locked->code,
                'revision' => $latest + 1,
                'status' => 'active',
                'previous_revision_id' => $locked->id,
                'created_by' => $this->uuidOrNull($actorId),
            ]));
            $this->syncItems($revision, $items);
            $locked->update(['status' => 'obsolete']);
            $this->ledger->record('QMC_INSPECTION_PLAN_REVISED', $revision, ['code' => $revision->code, 'from' => $locked->revision, 'to' => $revision->revision]);

            return $revision->load('items');
        });
    }

    public function delete(InspectionPlan $plan): void
    {
        DB::transaction(function () use ($plan): void {
            if (Inspection::query()->where('plan_id', $plan->id)->exists()) {
                throw $this->dictionary->invalid('plan', 'plan_has_inspections');
            }

            InspectionPlanItem::query()->where('plan_id', $plan->id)->forceDelete();
            // A plan that was never used leaves no trace, so that its code can be used again (the unique key covers soft deleted rows).
            $plan->forceDelete();
        });
    }

    /**
     * A plan is edited in place while it is a draft or has never been used; otherwise a revision is needed.
     */
    private function assertEditable(InspectionPlan $plan): void
    {
        if ($plan->status === 'draft') {
            return;
        }

        if ($plan->status === 'obsolete' || Inspection::query()->where('plan_id', $plan->id)->exists()) {
            throw $this->dictionary->invalid('status', 'plan_locked', ['status' => $plan->status]);
        }
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function planAttributes(array $data, bool $withCode = false): array
    {
        return array_intersect_key($data, array_flip([
            ...($withCode ? ['code'] : []), 'name', 'scope', 'item_id', 'item_category', 'production_order_id', 'production_order_reference', 'standards', 'sampling_method', 'aql_level', 'sample_size', 'description', 'is_active',
        ]));
    }

    /**
     * Replaces the characteristics of a plan.
     *
     * @param  array<int, array<string, mixed>>  $items
     */
    private function syncItems(InspectionPlan $plan, array $items): void
    {
        InspectionPlanItem::query()->where('plan_id', $plan->id)->forceDelete();

        foreach (array_values($items) as $index => $item) {
            InspectionPlanItem::create([
                'tenant_id' => $plan->tenant_id,
                'plan_id' => $plan->id,
                'characteristic_code' => $item['characteristic_code'],
                'name' => $item['name'],
                'inspection_type' => $item['inspection_type'],
                'unit' => $item['unit'] ?? null,
                'nominal' => $item['nominal'] ?? null,
                'lsl' => $item['lsl'] ?? null,
                'usl' => $item['usl'] ?? null,
                'warning_margin_pct' => $item['warning_margin_pct'] ?? 10,
                'severity' => $item['severity'] ?? 'minor',
                'instrument_type' => $item['instrument_type'] ?? null,
                'is_mandatory' => (bool) ($item['is_mandatory'] ?? true),
                'sort_order' => $item['sort_order'] ?? $index,
                'max_defects' => $item['max_defects'] ?? null,
                'notes' => $item['notes'] ?? null,
            ]);
        }
    }
}
