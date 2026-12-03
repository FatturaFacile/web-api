<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services;

use Illuminate\Auth\Access\AuthorizationException;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\Quality\Models\QmsInstrument;
use Modules\Quality\Models\QmsNonconformity;
use Modules\Quality\Services\NonconformityService;
use Modules\Quality\Services\QualityLedger;
use Modules\Quality\Services\QualityNumbers;
use Modules\QualityMaintenance\Domain\Services\ToleranceEvaluator;
use Modules\QualityMaintenance\Models\Inspection;
use Modules\QualityMaintenance\Models\InspectionPlan;
use Modules\QualityMaintenance\Models\InspectionPlanItem;
use Modules\QualityMaintenance\Models\InspectionResult;
use Modules\QualityMaintenance\Models\NcrDetail;
use Modules\QualityMaintenance\Services\Concerns\ScopedToTenant;

/**
 * Execution of inspections. An inspection starts from an active plan revision and creates one pending result row per characteristic (a snapshot of the
 * plan item). Results are recorded idempotently and evaluated by the ToleranceEvaluator; instruments that are overdue, quarantined or retired are refused.
 *
 * Completion rules: every mandatory characteristic needs a result; a failed critical or major characteristic rejects the inspection; a failed minor
 * characteristic or a reading near a limit makes it conditionally approved; otherwise it passes. A rejected inspection opens a non-conformity of the quality
 * module automatically (auto_ncr, on by default); never more than one per inspection.
 */
final readonly class InspectionService
{
    use ScopedToTenant;

    private const array SeverityRank = ['minor' => 1, 'major' => 2, 'critical' => 3];

    public function __construct(
        private ToleranceEvaluator $evaluator,
        private QualityNumbers $numbers,
        private QualityLedger $ledger,
        private NonconformityService $nonconformities,
        private QmcDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = Inspection::query()->with('plan:id,code,name,revision');

        foreach (['status', 'type', 'plan_id', 'reference_type', 'lot_number', 'inspector_id'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, $filters[$column]);
            }
        }

        if (! empty($filters['from'])) {
            $query->whereDate('created_at', '>=', $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->whereDate('created_at', '<=', $filters['to']);
        }

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(number) LIKE ?', [$term])->orWhereRaw('LOWER(lot_number) LIKE ?', [$term])->orWhereRaw('LOWER(serial_number) LIKE ?', [$term]));
        }

        return $query->orderByDesc('created_at')->paginate($perPage);
    }

    public function find(string $id): Inspection
    {
        return Inspection::query()->with(['plan:id,code,name,revision', 'results'])->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function start(array $data, ?string $actorId): Inspection
    {
        $tenantId = $this->tenantId();

        return DB::transaction(function () use ($data, $actorId, $tenantId): Inspection {
            $plan = InspectionPlan::query()->findOrFail($data['plan_id']);

            if ($plan->status !== 'active') {
                throw $this->dictionary->invalid('plan_id', 'plan_not_active', ['status' => $plan->status]);
            }

            $inspection = Inspection::create([
                'tenant_id' => $tenantId,
                'number' => $this->numbers->next('qmc_inspections', 'INSP', $tenantId),
                'plan_id' => $plan->id,
                'plan_revision' => $plan->revision,
                'type' => $plan->scope,
                'status' => 'pending',
                'lot_number' => $data['lot_number'] ?? null,
                'serial_number' => $data['serial_number'] ?? null,
                'reference_type' => $data['reference_type'] ?? null,
                'reference_id' => $data['reference_id'] ?? null,
                'reference_label' => $data['reference_label'] ?? null,
                'inspector_id' => $data['inspector_id'] ?? $this->uuidOrNull($actorId),
                'quantity_inspected' => $data['quantity_inspected'] ?? null,
                'auto_ncr' => (bool) ($data['auto_ncr'] ?? true),
            ]);

            InspectionPlanItem::query()->where('plan_id', $plan->id)->orderBy('sort_order')->get()->each(static function (InspectionPlanItem $item) use ($inspection, $tenantId): void {
                InspectionResult::create([
                    'tenant_id' => $tenantId,
                    'inspection_id' => $inspection->id,
                    'plan_item_id' => $item->id,
                    'characteristic_code' => $item->characteristic_code,
                    'name' => $item->name,
                    'inspection_type' => $item->inspection_type,
                    'unit' => $item->unit,
                    'nominal' => $item->nominal,
                    'lsl' => $item->lsl,
                    'usl' => $item->usl,
                    'warning_margin_pct' => $item->warning_margin_pct,
                    'severity' => $item->severity,
                    'is_mandatory' => $item->is_mandatory,
                    'max_defects' => $item->max_defects,
                    'sort_order' => $item->sort_order,
                ]);
            });

            $this->ledger->record('QMC_INSPECTION_STARTED', $inspection, ['plan' => $plan->code, 'revision' => $plan->revision]);

            return $this->find((string) $inspection->id);
        });
    }

    /**
     * Records and evaluates results; calling it again with the same payload leaves the same state (upsert by characteristic).
     *
     * @param  list<array<string, mixed>>  $results
     */
    public function recordResults(Inspection $inspection, array $results, ?string $instrumentId, ?string $actorId): Inspection
    {
        return DB::transaction(function () use ($inspection, $results, $instrumentId, $actorId): Inspection {
            $locked = Inspection::query()->whereKey($inspection->id)->lockForUpdate()->firstOrFail();
            $this->assertOpen($locked);

            $instrumentIds = array_values(array_unique(array_filter([$instrumentId, ...array_map(static fn (array $row): ?string => $row['instrument_id'] ?? null, $results)])));
            $this->assertInstrumentsUsable($instrumentIds);

            $rows = InspectionResult::query()->where('inspection_id', $locked->id)->get()->keyBy('characteristic_code');

            foreach ($results as $input) {
                /** @var InspectionResult|null $row */
                $row = $rows->get($input['characteristic_code']);

                if ($row === null) {
                    throw $this->dictionary->invalid('results', 'unknown_characteristic', ['code' => $input['characteristic_code']]);
                }

                $this->applyResult($row, $input, $instrumentId);
            }

            $locked->update([
                'status' => 'in_progress',
                'inspector_id' => $locked->inspector_id ?? $this->uuidOrNull($actorId),
                'inspected_at' => $locked->inspected_at ?? now(),
                'instrument_id' => $instrumentId ?? $locked->instrument_id,
            ]);

            return $this->find((string) $locked->id);
        });
    }

    /**
     * @param  array<string, mixed>  $options  auto_ncr, override_status, disposition_notes, quantity_inspected, quantity_rejected
     */
    public function complete(Inspection $inspection, array $options, ?string $actorId, bool $canApprove): Inspection
    {
        return DB::transaction(function () use ($inspection, $options, $actorId, $canApprove): Inspection {
            $locked = Inspection::query()->whereKey($inspection->id)->lockForUpdate()->firstOrFail();
            $this->assertOpen($locked);

            $results = InspectionResult::query()->where('inspection_id', $locked->id)->get();
            $missing = $results->filter(static fn (InspectionResult $result): bool => $result->is_mandatory && $result->outcome === null);

            if ($missing->isNotEmpty()) {
                throw $this->dictionary->invalid('results', 'mandatory_results_missing', ['codes' => $missing->pluck('characteristic_code')->implode(', ')]);
            }

            $computed = $this->computeStatus($results);
            $final = $computed;
            $overrideStatus = $options['override_status'] ?? null;

            if ($overrideStatus !== null && $overrideStatus !== $computed) {
                if (! $canApprove) {
                    throw new AuthorizationException;
                }

                if (blank($options['disposition_notes'] ?? null)) {
                    throw $this->dictionary->invalid('disposition_notes', 'override_notes_required');
                }

                $final = (string) $overrideStatus;
            }

            $locked->update([
                'status' => $final,
                'computed_status' => $computed,
                'overridden_by' => $final !== $computed ? $this->uuidOrNull($actorId) : null,
                'disposition_notes' => $options['disposition_notes'] ?? $locked->disposition_notes,
                'quantity_inspected' => $options['quantity_inspected'] ?? $locked->quantity_inspected,
                'quantity_rejected' => $options['quantity_rejected'] ?? $locked->quantity_rejected,
                'auto_ncr' => (bool) ($options['auto_ncr'] ?? $locked->auto_ncr),
                'inspected_at' => $locked->inspected_at ?? now(),
                'completed_at' => now(),
                'completed_by' => $this->uuidOrNull($actorId),
            ]);

            $this->ledger->record('QMC_INSPECTION_COMPLETED', $locked, ['status' => $final, 'computed' => $computed]);

            if ($final === 'rejected' && $locked->auto_ncr) {
                $this->raiseNcr($locked, $actorId);
            }

            return $this->find((string) $locked->id);
        });
    }

    /**
     * Opens the non-conformity of a completed inspection; when it already has one, that one is returned (never two NCRs per inspection).
     */
    public function createNcr(Inspection $inspection, ?string $actorId): QmsNonconformity
    {
        return DB::transaction(function () use ($inspection, $actorId): QmsNonconformity {
            $locked = Inspection::query()->whereKey($inspection->id)->lockForUpdate()->firstOrFail();

            if (! in_array($locked->status, Inspection::FinalStatuses, true)) {
                throw $this->dictionary->invalid('status', 'inspection_not_completed', ['status' => $locked->status]);
            }

            return $this->raiseNcr($locked, $actorId);
        });
    }

    /**
     * @param  Collection<int, InspectionResult>  $results
     */
    private function computeStatus(Collection $results): string
    {
        $failed = $results->where('outcome', ToleranceEvaluator::Fail);

        if ($failed->contains(static fn (InspectionResult $result): bool => in_array($result->severity, ['critical', 'major'], true))) {
            return 'rejected';
        }

        if ($failed->isNotEmpty() || $results->contains(static fn (InspectionResult $result): bool => $result->outcome === ToleranceEvaluator::Warning)) {
            return 'conditionally_approved';
        }

        return 'passed';
    }

    private function raiseNcr(Inspection $inspection, ?string $actorId): QmsNonconformity
    {
        if ($inspection->ncr_id !== null) {
            $existing = QmsNonconformity::query()->find($inspection->ncr_id);

            if ($existing !== null) {
                return $existing;
            }
        }

        $plan = InspectionPlan::query()->findOrFail($inspection->plan_id);
        $failed = InspectionResult::query()->where('inspection_id', $inspection->id)->where('outcome', ToleranceEvaluator::Fail)->orderBy('sort_order')->get();
        $worst = $failed->map(static fn (InspectionResult $result): int => self::SeverityRank[$result->severity] ?? 1)->max() ?? 1;
        $severity = array_search($worst, self::SeverityRank, true);

        $lines = $failed->map(static function (InspectionResult $result): string {
            $measure = match ($result->inspection_type) {
                'quantitative' => (string) (float) $result->measured_value.' '.$result->unit.' ['.($result->lsl !== null ? (float) $result->lsl : '-').' .. '.($result->usl !== null ? (float) $result->usl : '-').']',
                'attribute' => (string) $result->defect_count.' / '.(string) ($result->max_defects ?? 0),
                default => (string) $result->qualitative_result,
            };

            return '- '.$result->characteristic_code.' '.$result->name.': '.trim($measure).' ('.$result->severity.')';
        })->implode("\n");

        $ncr = $this->nonconformities->create($this->tenantId(), [
            'title' => mb_substr($inspection->number.' · '.$plan->name, 0, 250),
            'description' => $lines === '' ? null : $lines,
            'source' => match ($inspection->type) {
                'incoming' => 'supplier',
                'in_process', 'final' => 'manufacturing',
                default => 'internal',
            },
            'severity' => $failed->isEmpty() ? 'minor' : (string) $severity,
            'detected_at' => now()->toDateString(),
            'owner_id' => $inspection->inspector_id,
        ], $actorId);

        NcrDetail::create([
            'tenant_id' => $this->tenantId(),
            'ncr_id' => $ncr->id,
            'product_id' => $plan->item_id,
            'lot_number' => $inspection->lot_number,
            'quantity_affected' => $inspection->quantity_inspected ?? 0,
            'quantity_defective' => $inspection->quantity_rejected ?? 0,
            'extended_status' => 'open',
            'inspection_id' => $inspection->id,
        ]);

        $inspection->update(['ncr_id' => $ncr->id]);
        $this->ledger->record('QMC_INSPECTION_NCR_RAISED', $inspection, ['ncr' => $ncr->number, 'severity' => $ncr->severity]);

        return $ncr;
    }

    /**
     * @param  array<string, mixed>  $input
     */
    private function applyResult(InspectionResult $row, array $input, ?string $inspectionInstrumentId): void
    {
        $measured = $input['measured_value'] ?? null;
        $defects = isset($input['defect_count']) ? (int) $input['defect_count'] : null;
        $verdict = $input['qualitative_result'] ?? null;

        $outcome = $this->evaluator->evaluate(
            $row->inspection_type,
            ['nominal' => $row->nominal, 'lsl' => $row->lsl, 'usl' => $row->usl, 'warning_margin_pct' => $row->warning_margin_pct, 'max_defects' => $row->max_defects],
            $measured,
            $defects,
            $verdict,
        );

        $row->update([
            'measured_value' => $row->inspection_type === 'quantitative' ? $measured : null,
            'defect_count' => $row->inspection_type === 'attribute' ? $defects : null,
            'qualitative_result' => $row->inspection_type === 'qualitative' ? $verdict : null,
            'outcome' => $outcome,
            'instrument_id' => $input['instrument_id'] ?? $inspectionInstrumentId,
            'measured_at' => $outcome === null ? null : ($input['measured_at'] ?? now()),
            'notes' => $input['notes'] ?? null,
        ]);
    }

    /**
     * @param  list<string>  $instrumentIds
     */
    private function assertInstrumentsUsable(array $instrumentIds): void
    {
        foreach ($instrumentIds as $instrumentId) {
            $instrument = QmsInstrument::query()->find($instrumentId);

            if ($instrument === null) {
                throw $this->dictionary->invalid('instrument_id', 'instrument_not_found');
            }

            if (! in_array($instrument->calibrationStatus(), ['valid', 'due_soon'], true)) {
                throw $this->dictionary->invalid('instrument_id', 'instrument_not_calibrated', ['code' => $instrument->code, 'status' => $instrument->calibrationStatus()]);
            }
        }
    }

    private function assertOpen(Inspection $inspection): void
    {
        if (! in_array($inspection->status, ['pending', 'in_progress'], true)) {
            throw $this->dictionary->invalid('status', 'inspection_closed', ['status' => $inspection->status]);
        }
    }
}
