<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Domain\Exceptions\EamRuleViolation;
use Modules\IndustrialEam\Domain\ValueObjects\RegisterContext;
use Modules\IndustrialEam\Models\EamAsset;
use Modules\IndustrialEam\Models\EamInspectionSchedule;
use Modules\IndustrialEam\Models\EamRegisterEntry;
use Modules\IndustrialEam\Models\EamWorkOrder;

/**
 * The safety compliance register of the company (SUVA / EKAS, D.Lgs. 81/08 Art. 71): append only entries signed with an HMAC and chained by hash per
 * jurisdiction, the statutory inspection schedules with their due dates and the register written automatically when a work order is completed.
 */
final class SafetyRegisterService
{
    public function __construct(private readonly StrategyResolver $strategies) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, EamRegisterEntry>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return EamRegisterEntry::query()
            ->with(['asset:id,asset_code,name', 'workOrder:id,work_order_number'])
            ->when(isset($filters['jurisdiction']), static fn (Builder $query) => $query->where('jurisdiction', $filters['jurisdiction']))
            ->when(isset($filters['asset_id']), static fn (Builder $query) => $query->where('asset_id', $filters['asset_id']))
            ->when(isset($filters['outcome']), static fn (Builder $query) => $query->where('outcome', $filters['outcome']))
            ->when(isset($filters['from']), static fn (Builder $query) => $query->whereDate('signed_at', '>=', $filters['from']))
            ->when(isset($filters['to']), static fn (Builder $query) => $query->whereDate('signed_at', '<=', $filters['to']))
            ->orderByDesc('signed_at')
            ->orderByDesc('id')
            ->paginate($perPage);
    }

    /**
     * Entries of the register in the order they were written.
     *
     * @return Collection<int, EamRegisterEntry>
     */
    public function entries(Jurisdiction $jurisdiction, ?string $from = null, ?string $to = null): Collection
    {
        return EamRegisterEntry::query()
            ->with(['asset:id,asset_code,name', 'workOrder:id,work_order_number'])
            ->where('jurisdiction', $jurisdiction->value)
            ->when($from !== null, static fn (Builder $query) => $query->whereDate('signed_at', '>=', $from))
            ->when($to !== null, static fn (Builder $query) => $query->whereDate('signed_at', '<=', $to))
            ->orderBy('id')
            ->get();
    }

    /**
     * The register entry of a completed work order: the strategy of the asset's jurisdiction judges the order (LOTO permit, checklist, tax credit appraisal)
     * and shapes the snapshot; an explicit outcome of the inspector wins.
     *
     * @param  array<string, mixed>  $inspection  inspection_outcome, inspector_name, inspector_license_or_body, next_mandatory_inspection_date, inspection_type, checklist_results
     */
    public function recordFromWorkOrder(EamWorkOrder $workOrder, EamAsset $asset, array $inspection, ?string $userId, ?string $userName): EamRegisterEntry
    {
        $strategy = $this->strategies->for($asset->jurisdiction);
        $steps = $workOrder->loto_instructions_json['steps'] ?? [];
        $done = $workOrder->loto_checklist_completed_json['completed_steps'] ?? [];

        $context = new RegisterContext(
            assetCode: $asset->asset_code,
            assetName: $asset->name,
            maintenanceType: $workOrder->maintenance_type->value,
            workOrderNumber: $workOrder->work_order_number,
            requiresLoto: $workOrder->requires_loto,
            permitSigned: $workOrder->safety_permit_signed,
            lotoStepsDone: count($done),
            lotoStepsTotal: count($steps),
            downtimeMinutes: $workOrder->actual_downtime_minutes,
            taxCreditProgram: $asset->tax_credit_program,
            appraisalReference: $asset->sworn_appraisal_reference,
            appraisalDate: $asset->sworn_appraisal_date?->toDateString(),
            outcomeOverride: isset($inspection['inspection_outcome']) ? InspectionOutcome::from((string) $inspection['inspection_outcome']) : null,
        );

        $outcome = $strategy->evaluateOutcome($context);
        $type = (string) ($inspection['inspection_type'] ?? ($workOrder->maintenance_type->value === 'SafetyInspection' ? 'safety_inspection' : 'maintenance_intervention'));

        $snapshot = $strategy->snapshot($context, $outcome) + [
            'loto_checklist' => $workOrder->loto_checklist_completed_json,
            'checklist_results' => $inspection['checklist_results'] ?? null,
            'failure_code_iso14224' => $workOrder->failure_code_iso14224,
        ];

        return $this->append($asset, [
            'work_order_id' => (string) $workOrder->id,
            'jurisdiction' => $asset->jurisdiction,
            'regulation_reference' => $strategy->inspectionReference($type),
            'inspection_type' => $type,
            'checklist_snapshot_json' => $snapshot,
            'outcome' => $outcome,
            'next_mandatory_inspection_date' => $inspection['next_mandatory_inspection_date'] ?? null,
            'inspector_name' => (string) ($inspection['inspector_name'] ?? $userName ?? 'n/a'),
            'inspector_license_or_body' => $inspection['inspector_license_or_body'] ?? null,
            'notes' => null,
        ], $userId);
    }

    /**
     * A statutory or internal inspection recorded by hand (an external body visited the plant, the employer checked the machine register).
     *
     * @param  array<string, mixed>  $data
     */
    public function recordInspection(array $data, ?string $userId): EamRegisterEntry
    {
        $asset = EamAsset::query()->findOrFail($data['asset_id']);
        $jurisdiction = isset($data['jurisdiction']) ? Jurisdiction::from((string) $data['jurisdiction']) : $asset->jurisdiction;
        $strategy = $this->strategies->for($jurisdiction);
        $outcome = InspectionOutcome::from((string) $data['outcome']);
        $type = (string) $data['inspection_type'];

        $snapshot = [
            'asset_code' => $asset->asset_code,
            'asset_name' => $asset->name,
            'template' => $data['checklist_template_code'] ?? $strategy->inspectionTemplateCode(),
            'checklist_results' => $data['checklist_results'] ?? null,
            'regulation' => $strategy->regulationReference(),
            'outcome' => $outcome->value,
            'tax_credit' => $jurisdiction === Jurisdiction::ItDlgs81 ? [
                'program' => $asset->tax_credit_program->value,
                'appraisal_reference' => $asset->sworn_appraisal_reference,
                'appraisal_date' => $asset->sworn_appraisal_date?->toDateString(),
            ] : null,
        ];

        return $this->append($asset, [
            'work_order_id' => null,
            'jurisdiction' => $jurisdiction,
            'regulation_reference' => $strategy->inspectionReference($type),
            'inspection_type' => $type,
            'checklist_snapshot_json' => $snapshot,
            'outcome' => $outcome,
            'next_mandatory_inspection_date' => $data['next_mandatory_inspection_date'] ?? null,
            'inspector_name' => (string) $data['inspector_name'],
            'inspector_license_or_body' => $data['inspector_license_or_body'] ?? null,
            'notes' => $data['notes'] ?? null,
        ], $userId);
    }

    /**
     * Recomputes the hash chain of a jurisdiction; false as soon as an entry was altered or removed.
     */
    public function chainIsValid(Jurisdiction $jurisdiction): bool
    {
        $previous = null;

        foreach ($this->entries($jurisdiction) as $entry) {
            if ($entry->previous_hash !== $previous || ! hash_equals($this->hash($entry), $entry->entry_hash)) {
                return false;
            }

            $previous = $entry->entry_hash;
        }

        return true;
    }

    /**
     * The statutory inspection schedules with their status against today: overdue, due soon (within the window) or ok, plus the compliance findings of the
     * asset.
     *
     * @return Collection<int, EamInspectionSchedule>
     */
    public function due(?Jurisdiction $jurisdiction, ?int $days = null): Collection
    {
        $window = $days ?? (int) config('eam.due_soon_days', 60);
        $today = CarbonImmutable::today();

        $schedules = EamInspectionSchedule::query()
            ->with('asset:id,asset_code,name,tax_credit_program,sworn_appraisal_reference,jurisdiction')
            ->where('is_active', true)
            ->when($jurisdiction !== null, static fn (Builder $query) => $query->where('jurisdiction', $jurisdiction?->value))
            ->orderByRaw('CASE WHEN next_due_on IS NULL THEN 0 ELSE 1 END')
            ->orderBy('next_due_on')
            ->get();

        foreach ($schedules as $schedule) {
            $this->decorateSchedule($schedule, $today, $window);
        }

        return $schedules;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function createSchedule(array $data, ?string $userId): EamInspectionSchedule
    {
        $asset = EamAsset::query()->findOrFail($data['asset_id']);
        $jurisdiction = Jurisdiction::from((string) ($data['jurisdiction'] ?? $asset->jurisdiction->value));
        $strategy = $this->strategies->for($jurisdiction);
        $default = $strategy->statutoryInspections()[(string) $data['inspection_type']] ?? null;

        $interval = (int) ($data['interval_months'] ?? $default['interval_months'] ?? 0);

        if ($interval <= 0) {
            throw EamRuleViolation::because('interval_required');
        }

        $existing = EamInspectionSchedule::withTrashed()->where('asset_id', $asset->id)->where('inspection_type', $data['inspection_type'])->first();

        if ($existing instanceof EamInspectionSchedule && ! $existing->trashed()) {
            throw EamRuleViolation::because('schedule_exists', [], 409);
        }

        $last = isset($data['last_inspected_on']) ? CarbonImmutable::parse((string) $data['last_inspected_on']) : null;

        $values = [
            'jurisdiction' => $jurisdiction,
            'regulation_reference' => $data['regulation_reference'] ?? $default['reference'] ?? $strategy->regulationReference(),
            'inspecting_body' => $data['inspecting_body'] ?? $default['body'] ?? null,
            'interval_months' => $interval,
            'last_inspected_on' => $last?->toDateString(),
            'next_due_on' => ($last ?? CarbonImmutable::today())->addMonthsNoOverflow($last !== null ? $interval : 0)->toDateString(),
            'is_active' => $data['is_active'] ?? true,
        ];

        if ($existing instanceof EamInspectionSchedule) {
            // The schedule was deleted before: bring it back (the unique key covers deleted rows).
            $existing->restore();
            $existing->forceFill($values + ['updated_by' => $userId])->save();
            $schedule = $existing;
        } else {
            $schedule = EamInspectionSchedule::query()->create(['asset_id' => $asset->id, 'inspection_type' => $data['inspection_type'], 'created_by' => $userId] + $values);
        }

        return $this->scheduleView($schedule);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateSchedule(string $id, array $data, ?string $userId): EamInspectionSchedule
    {
        $schedule = EamInspectionSchedule::query()->findOrFail($id);
        $schedule->fill(array_intersect_key($data, array_flip(['inspection_type', 'regulation_reference', 'inspecting_body', 'interval_months', 'last_inspected_on', 'is_active'])) + ['updated_by' => $userId]);

        if (array_key_exists('last_inspected_on', $data) || array_key_exists('interval_months', $data)) {
            $last = $schedule->last_inspected_on;
            $schedule->next_due_on = $last !== null ? CarbonImmutable::parse($last)->addMonthsNoOverflow($schedule->interval_months) : CarbonImmutable::today();
        }

        $schedule->save();

        return $this->scheduleView($schedule);
    }

    public function deleteSchedule(string $id): void
    {
        EamInspectionSchedule::query()->findOrFail($id)->delete();
    }

    public function findSchedule(string $id): EamInspectionSchedule
    {
        return $this->scheduleView(EamInspectionSchedule::query()->findOrFail($id));
    }

    /**
     * @param  array<string, mixed>  $attributes
     */
    private function append(EamAsset $asset, array $attributes, ?string $userId): EamRegisterEntry
    {
        return DB::transaction(function () use ($asset, $attributes, $userId): EamRegisterEntry {
            /** @var Jurisdiction $jurisdiction */
            $jurisdiction = $attributes['jurisdiction'];
            /** @var InspectionOutcome $outcome */
            $outcome = $attributes['outcome'];
            $signedAt = CarbonImmutable::now()->startOfSecond();
            // The snapshot is hashed as it is read back from the database (plain JSON types), so the chain verifies after a reload.
            $attributes['checklist_snapshot_json'] = (array) json_decode((string) json_encode($attributes['checklist_snapshot_json']), true);

            $schedule = EamInspectionSchedule::query()->where('asset_id', $asset->id)->where('inspection_type', $attributes['inspection_type'])->where('is_active', true)->first();
            $next = $attributes['next_mandatory_inspection_date'] ?? null;

            if ($next === null && $schedule instanceof EamInspectionSchedule && ! $outcome->blocksOperation()) {
                $next = $signedAt->addMonthsNoOverflow($schedule->interval_months)->toDateString();
            }

            $previous = EamRegisterEntry::query()->where('jurisdiction', $jurisdiction->value)->orderByDesc('id')->lockForUpdate()->first();

            $entry = new EamRegisterEntry($attributes + [
                'schedule_id' => $schedule?->id,
                'next_mandatory_inspection_date' => $next,
                'signed_at' => $signedAt,
                'signed_by' => $userId,
                'created_by' => $userId,
            ]);
            $entry->forceFill([
                'schedule_id' => $schedule?->id,
                'next_mandatory_inspection_date' => $next,
                'previous_hash' => $previous?->entry_hash,
                'signed_at' => $signedAt,
                'signed_by' => $userId,
            ]);
            $entry->entry_hash = $this->hash($entry);
            $entry->digital_signature_payload = (string) json_encode([
                'algorithm' => 'HMAC-SHA256',
                'signed_at' => $signedAt->utc()->format('Y-m-d\TH:i:s\Z'),
                'signed_by' => $userId,
                'signature' => hash_hmac('sha256', $entry->entry_hash, (string) config('app.key')),
            ], JSON_UNESCAPED_SLASHES);
            $entry->save();

            if ($schedule instanceof EamInspectionSchedule && ! $outcome->blocksOperation()) {
                $schedule->forceFill([
                    'last_inspected_on' => $signedAt->toDateString(),
                    'next_due_on' => $signedAt->addMonthsNoOverflow($schedule->interval_months)->toDateString(),
                ])->save();
            }

            return $entry->load(['asset:id,asset_code,name', 'workOrder:id,work_order_number']);
        });
    }

    /** SHA-256 over the canonical content of the entry and the hash of the previous one. */
    private function hash(EamRegisterEntry $entry): string
    {
        return hash('sha256', $this->canonical([
            'asset_id' => (string) $entry->asset_id,
            'work_order_id' => $entry->work_order_id,
            'jurisdiction' => $entry->jurisdiction->value,
            'regulation_reference' => $entry->regulation_reference,
            'inspection_type' => $entry->inspection_type,
            'checklist_snapshot' => $entry->checklist_snapshot_json,
            'outcome' => $entry->outcome->value,
            'next_mandatory_inspection_date' => $entry->next_mandatory_inspection_date?->toDateString(),
            'inspector_name' => $entry->inspector_name,
            'inspector_license_or_body' => $entry->inspector_license_or_body,
            'notes' => $entry->notes,
            'signed_at' => CarbonImmutable::instance($entry->signed_at)->utc()->format('Y-m-d\TH:i:s\Z'),
            'previous_hash' => $entry->previous_hash,
        ]));
    }

    /**
     * @param  array<array-key, mixed>  $value
     */
    private function canonical(array $value): string
    {
        $sort = static function (array $input) use (&$sort): array {
            ksort($input);

            foreach ($input as $key => $item) {
                if (is_array($item)) {
                    $input[$key] = $sort($item);
                }
            }

            return $input;
        };

        return (string) json_encode($sort($value), JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_PRESERVE_ZERO_FRACTION);
    }

    private function scheduleView(EamInspectionSchedule $schedule): EamInspectionSchedule
    {
        $schedule->load('asset:id,asset_code,name,tax_credit_program,sworn_appraisal_reference,jurisdiction');
        $this->decorateSchedule($schedule, CarbonImmutable::today(), (int) config('eam.due_soon_days', 60));

        return $schedule;
    }

    private function decorateSchedule(EamInspectionSchedule $schedule, CarbonImmutable $today, int $window): void
    {
        $due = $schedule->next_due_on !== null ? CarbonImmutable::parse($schedule->next_due_on)->startOfDay() : null;
        $days = $due !== null ? (int) $today->diffInDays($due, false) : null;
        $status = $days === null || $days < 0 ? 'overdue' : ($days <= $window ? 'due_soon' : 'ok');
        $asset = $schedule->asset;

        $schedule->setAttribute('days_to_due', $days);
        $schedule->setAttribute('due_status', $status);
        $schedule->setAttribute('findings', $asset instanceof EamAsset ? $this->strategies->for($schedule->jurisdiction)->findings($asset->tax_credit_program, $asset->sworn_appraisal_reference) : []);
    }
}
