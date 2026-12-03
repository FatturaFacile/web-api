<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\QualityInspection\Application\Commands\ExecuteNcrDispositionCommand;
use Modules\QualityInspection\Application\Commands\OpenNonConformanceReportCommand;
use Modules\QualityInspection\Application\Commands\RecordQualityCheckMeasurementsCommand;
use Modules\QualityInspection\Application\Commands\TriggerQualityInspectionCheckCommand;
use Modules\QualityInspection\Contracts\ErpGateway;
use Modules\QualityInspection\Domain\Enums\CheckType;
use Modules\QualityInspection\Domain\Enums\InspectionResult;
use Modules\QualityInspection\Domain\Enums\InspectionStatus;
use Modules\QualityInspection\Domain\Enums\NcrDisposition;
use Modules\QualityInspection\Domain\Enums\NcrSeverity;
use Modules\QualityInspection\Domain\Enums\NcrSource;
use Modules\QualityInspection\Domain\Enums\NcrStatus;
use Modules\QualityInspection\Domain\Enums\SamplingMethod;
use Modules\QualityInspection\Domain\Enums\TriggerStage;
use Modules\QualityInspection\Domain\Exceptions\QualityInspectionException;
use Modules\QualityInspection\Domain\Services\AqlSamplingPlan;
use Modules\QualityInspection\Domain\Services\ToleranceEvaluator;
use Modules\QualityInspection\Models\QiCheckParameter;
use Modules\QualityInspection\Models\QiControlPlan;
use Modules\QualityInspection\Models\QiInspection;
use Modules\QualityInspection\Models\QiInspectionMeasurement;
use Modules\QualityInspection\Models\QiNcr;

/**
 * Inspection executions: opened from the control plans (by hand or by a domain event of receiving, production or shipping), filled with
 * measurements whose tolerance is evaluated on entry, and closed with an overall result. A failed inspection opens an NCR (the lot goes
 * into quarantine); a pass releases the lot; a concession lets a failed inspection through with a recorded reason.
 */
final readonly class InspectionService
{
    /** Stages at which the lot is held (quarantine) until the inspection passes. */
    private const array HoldStages = ['inbound_goods_receipt', 'final_production_output'];

    public function __construct(
        private ControlPlanService $plans,
        private NcrService $ncrs,
        private ErpGateway $erp,
        private QiNumbers $numbers,
        private QiLedger $ledger,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  status, stage, result, product_id, lot_id, source_type, source_id, control_plan_id
     * @return LengthAwarePaginator<int, QiInspection>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return QiInspection::query()
            ->with('plan')
            ->when(isset($filters['status']), static fn ($query) => $query->where('status', (string) $filters['status']))
            ->when(isset($filters['stage']), static fn ($query) => $query->where('trigger_stage', (string) $filters['stage']))
            ->when(isset($filters['result']), static fn ($query) => $query->where('result', (string) $filters['result']))
            ->when(isset($filters['product_id']), static fn ($query) => $query->where('product_id', (string) $filters['product_id']))
            ->when(isset($filters['lot_id']), static fn ($query) => $query->where('lot_id', (string) $filters['lot_id']))
            ->when(isset($filters['source_type']), static fn ($query) => $query->where('source_type', (string) $filters['source_type']))
            ->when(isset($filters['source_id']), static fn ($query) => $query->where('source_id', (string) $filters['source_id']))
            ->when(isset($filters['control_plan_id']), static fn ($query) => $query->where('control_plan_id', (string) $filters['control_plan_id']))
            ->orderByRaw("CASE status WHEN 'pending' THEN 0 WHEN 'in_progress' THEN 1 ELSE 2 END")
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    public function find(string $id): QiInspection
    {
        return QiInspection::query()->with(['plan.parameters', 'measurements', 'ncr'])->findOrFail($id);
    }

    /**
     * Opens one inspection per applicable plan (or for the plan given), once per plan and source; existing ones are returned.
     *
     * @return Collection<int, QiInspection>
     */
    public function trigger(TriggerQualityInspectionCheckCommand $command): Collection
    {
        if ($command->controlPlanId !== null) {
            $plan = $this->plans->find($command->controlPlanId);

            if (! $plan->is_active) {
                throw QualityInspectionException::because('plan_inactive');
            }

            $applicable = collect([$plan]);
        } else {
            $applicable = $this->plans->applicable($command->stage, $command->productId);
        }

        return $applicable->map(fn (QiControlPlan $plan): QiInspection => DB::transaction(fn (): QiInspection => $this->open($plan, $command)));
    }

    public function recordMeasurements(RecordQualityCheckMeasurementsCommand $command): QiInspection
    {
        return DB::transaction(function () use ($command): QiInspection {
            /** @var QiInspection $inspection */
            $inspection = QiInspection::query()->whereKey($command->inspectionId)->lockForUpdate()->firstOrFail();
            $this->assertOpen($inspection);

            $parameters = QiCheckParameter::query()->where('control_plan_id', $inspection->control_plan_id)->get()->keyBy('id');

            foreach ($command->measurements as $entry) {
                $parameter = $parameters->get($entry['parameter_id']);

                if (! $parameter instanceof QiCheckParameter) {
                    throw QualityInspectionException::because('parameter_not_in_plan');
                }

                $this->storeMeasurement($inspection, $parameter, (int) ($entry['sample_index'] ?? 1), $entry);
            }

            $inspection->forceFill([
                'status' => InspectionStatus::IN_PROGRESS->value,
                'inspector_id' => $inspection->inspector_id ?? $command->inspectorId,
                'inspected_at' => $inspection->inspected_at ?? now(),
            ])->save();

            if ($command->complete) {
                $this->complete($inspection, $parameters, $command->inspectorId);
            }

            return $this->find($inspection->id);
        });
    }

    /**
     * Stores a photo or document as the evidence of a PhotoEvidence / DocumentUpload parameter; the check passes when the file is there.
     */
    public function attachEvidence(string $inspectionId, string $parameterId, int $sampleIndex, UploadedFile $file, ?string $note): QiInspectionMeasurement
    {
        return DB::transaction(function () use ($inspectionId, $parameterId, $sampleIndex, $file, $note): QiInspectionMeasurement {
            /** @var QiInspection $inspection */
            $inspection = QiInspection::query()->whereKey($inspectionId)->lockForUpdate()->firstOrFail();
            $this->assertOpen($inspection);

            $parameter = QiCheckParameter::query()->where('control_plan_id', $inspection->control_plan_id)->findOrFail($parameterId);

            if (! in_array($parameter->check_type, [CheckType::PHOTO_EVIDENCE->value, CheckType::DOCUMENT_UPLOAD->value], true)) {
                throw QualityInspectionException::because('parameter_takes_no_file');
            }

            $path = $file->store(QiStorage::directory($inspection->tenant_id, 'evidence/'.$inspection->id), QiStorage::disk());

            $measurement = QiInspectionMeasurement::query()->firstOrNew([
                'inspection_id' => $inspection->id,
                'parameter_id' => $parameter->id,
                'sample_index' => $sampleIndex,
            ]);
            $measurement->fill([
                'tenant_id' => $inspection->tenant_id,
                'passed' => true,
                'note' => $note,
                'attachment_path' => $path,
                'attachment_name' => $file->getClientOriginalName(),
                'attachment_mime' => $file->getClientMimeType(),
            ])->save();

            if ($inspection->status === InspectionStatus::PENDING->value) {
                $inspection->forceFill(['status' => InspectionStatus::IN_PROGRESS->value, 'inspected_at' => now()])->save();
            }

            return $measurement;
        });
    }

    /**
     * Lets a failed inspection through with a recorded reason (conditional pass). A pending disposition of its NCR becomes use-as-is.
     */
    public function concede(string $inspectionId, string $notes, ?string $actorId): QiInspection
    {
        if (trim($notes) === '') {
            throw QualityInspectionException::because('concession_notes_required');
        }

        return DB::transaction(function () use ($inspectionId, $notes, $actorId): QiInspection {
            /** @var QiInspection $inspection */
            $inspection = QiInspection::query()->whereKey($inspectionId)->lockForUpdate()->firstOrFail();

            if ($inspection->result !== InspectionResult::FAIL->value) {
                throw QualityInspectionException::because('only_failed_can_be_conceded');
            }

            $inspection->forceFill([
                'result' => InspectionResult::CONDITIONAL_PASS->value,
                'concession_notes' => $notes,
                'conceded_by' => $actorId,
                'blocks_release' => false,
            ])->save();

            $ncr = $inspection->ncr_id === null ? null : QiNcr::query()->find($inspection->ncr_id);

            if ($ncr instanceof QiNcr && $ncr->status === NcrStatus::OPEN->value && $ncr->disposition === NcrDisposition::PENDING->value) {
                $this->ncrs->disposition(new ExecuteNcrDispositionCommand($ncr->id, NcrDisposition::USE_AS_IS, $notes, actorId: $actorId));
            } else {
                $this->releaseLot($inspection, $actorId);
            }

            $this->ledger->record('QI_INSPECTION_CONCEDED', $inspection, ['by' => $actorId]);

            return $this->find($inspection->id);
        });
    }

    public function cancel(string $inspectionId, ?string $actorId): QiInspection
    {
        return DB::transaction(function () use ($inspectionId, $actorId): QiInspection {
            /** @var QiInspection $inspection */
            $inspection = QiInspection::query()->whereKey($inspectionId)->lockForUpdate()->firstOrFail();
            $this->assertOpen($inspection);

            $inspection->forceFill(['status' => InspectionStatus::CANCELLED->value, 'blocks_release' => false])->save();
            $this->releaseLot($inspection, $actorId);
            $this->ledger->record('QI_INSPECTION_CANCELLED', $inspection, ['by' => $actorId]);

            return $inspection;
        });
    }

    /**
     * The inspections that still block the release of a source document (pending, in progress or failed without a concession).
     *
     * @return Collection<int, QiInspection>
     */
    public function blocking(string $sourceType, string $sourceId): Collection
    {
        return QiInspection::query()
            ->where('source_type', $sourceType)
            ->where('source_id', $sourceId)
            ->where('blocks_release', true)
            ->where('status', '!=', InspectionStatus::CANCELLED->value)
            ->get();
    }

    private function open(QiControlPlan $plan, TriggerQualityInspectionCheckCommand $command): QiInspection
    {
        if ($command->sourceType !== null && $command->sourceId !== null) {
            $existing = QiInspection::query()
                ->where('control_plan_id', $plan->id)
                ->where('source_type', $command->sourceType)
                ->where('source_id', $command->sourceId)
                ->where('lot_code', $command->lotCode)
                ->where('status', '!=', InspectionStatus::CANCELLED->value)
                ->first();

            if ($existing instanceof QiInspection) {
                return $existing;
            }
        }

        [$sampleSize, $accept, $reject] = $this->sampling($plan, $command->quantity);
        $tenantId = $plan->tenant_id;

        $inspection = QiInspection::create([
            'tenant_id' => $tenantId,
            'number' => $this->numbers->next('qi_inspections', QiNumbers::Inspection, $tenantId),
            'control_plan_id' => $plan->id,
            'plan_version' => $plan->version,
            'trigger_stage' => $plan->trigger_stage,
            'source_type' => $command->sourceType,
            'source_id' => $command->sourceId,
            'source_reference' => $command->sourceReference,
            'product_id' => $command->productId ?? $plan->product_id,
            'lot_id' => $command->lotId ?? ($command->lotCode === null ? null : $this->erp->findLotId($command->productId ?? $plan->product_id, $command->lotCode)),
            'lot_code' => $command->lotCode,
            'serial_number' => $command->serialNumber,
            'supplier_id' => $command->supplierId,
            'customer_id' => $command->customerId,
            'inspector_id' => $command->inspectorId,
            'lot_quantity' => $command->quantity,
            'sample_size' => $sampleSize,
            'accept_number' => $accept,
            'reject_number' => $reject,
            'status' => InspectionStatus::PENDING->value,
            'result' => InspectionResult::PENDING->value,
            'blocks_release' => $plan->is_mandatory,
        ]);

        if ($inspection->lot_id !== null && $plan->is_mandatory && in_array($plan->trigger_stage, self::HoldStages, true)) {
            $this->erp->holdLot($inspection->lot_id, 'Inspection '.$inspection->number, $command->actorId);
        }

        $this->ledger->record('QI_INSPECTION_OPENED', $inspection, ['plan' => $plan->code, 'stage' => $plan->trigger_stage, 'sample_size' => $sampleSize]);

        return $inspection;
    }

    /**
     * @return array{0: int, 1: int|null, 2: int|null} sample size, accept number, reject number
     */
    private function sampling(QiControlPlan $plan, float $quantity): array
    {
        $units = max(1, (int) ceil($quantity));

        return match (SamplingMethod::from($plan->sampling_method)) {
            SamplingMethod::EVERY_UNIT => [$units, null, null],
            SamplingMethod::PERIODIC_EVERY_N => [max(1, (int) ceil($units / max(1, (int) $plan->sampling_every_n))), null, null],
            SamplingMethod::ISO2859_AQL => (static function () use ($plan, $units): array {
                $aql = AqlSamplingPlan::plan($units, (float) $plan->aql, $plan->inspection_level);

                return [$aql['sample_size'], $aql['accept'], $aql['reject']];
            })(),
        };
    }

    /**
     * @param  array<string, mixed>  $entry
     */
    private function storeMeasurement(QiInspection $inspection, QiCheckParameter $parameter, int $sampleIndex, array $entry): void
    {
        if ($sampleIndex < 1 || $sampleIndex > max(1, $inspection->sample_size)) {
            throw QualityInspectionException::because('sample_index_out_of_range');
        }

        $type = CheckType::from($parameter->check_type);
        $value = null;
        $passed = isset($entry['passed']) ? (bool) $entry['passed'] : null;

        if ($type === CheckType::QUANTITATIVE_MEASUREMENT) {
            if (! isset($entry['measured_value']) || ! is_numeric($entry['measured_value'])) {
                throw QualityInspectionException::because('measured_value_required');
            }

            $value = (float) $entry['measured_value'];
            $passed = ToleranceEvaluator::withinTolerance($value, $parameter->lowerLimit(), $parameter->upperLimit());
        } elseif ($type === CheckType::PASS_FAIL_VISUAL && $passed === null) {
            throw QualityInspectionException::because('pass_fail_required');
        }

        $measurement = QiInspectionMeasurement::query()->firstOrNew([
            'inspection_id' => $inspection->id,
            'parameter_id' => $parameter->id,
            'sample_index' => $sampleIndex,
        ]);

        if (in_array($type, [CheckType::PHOTO_EVIDENCE, CheckType::DOCUMENT_UPLOAD], true)) {
            if ($measurement->attachment_path === null && $passed !== false) {
                throw QualityInspectionException::because('evidence_file_required');
            }

            $passed ??= true;
        }

        $measurement->fill([
            'tenant_id' => $inspection->tenant_id,
            'measured_value' => $value,
            'passed' => $passed,
            'note' => $entry['note'] ?? $measurement->note,
        ])->save();
    }

    /**
     * @param  Collection<string, QiCheckParameter>  $parameters
     */
    private function complete(QiInspection $inspection, Collection $parameters, ?string $actorId): void
    {
        $measurements = QiInspectionMeasurement::query()->where('inspection_id', $inspection->id)->get();
        $missing = $parameters->filter(static fn (QiCheckParameter $parameter): bool => ! $measurements->contains('parameter_id', $parameter->id));

        if ($missing->isNotEmpty()) {
            throw QualityInspectionException::because('measurements_incomplete', ['parameters' => $missing->pluck('name')->values()->all()]);
        }

        $failed = $measurements->filter(static fn (QiInspectionMeasurement $measurement): bool => $measurement->passed === false);
        $criticalFailed = $failed->contains(static fn (QiInspectionMeasurement $measurement): bool => (bool) $parameters->get($measurement->parameter_id)?->is_critical);
        $failedUnits = $failed->pluck('sample_index')->unique()->count();
        $accepted = ! $criticalFailed && ($inspection->accept_number !== null ? $failedUnits <= $inspection->accept_number : $failedUnits === 0);

        $inspection->forceFill([
            'status' => InspectionStatus::COMPLETED->value,
            'result' => $accepted ? InspectionResult::PASS->value : InspectionResult::FAIL->value,
            'completed_at' => now(),
            'blocks_release' => ! $accepted,
        ])->save();

        if ($accepted) {
            $this->releaseLot($inspection, $actorId);
        } else {
            $ncr = $this->ncrs->open(new OpenNonConformanceReportCommand(
                title: 'Inspection '.$inspection->number.' failed',
                source: $this->sourceOf($inspection),
                severity: $criticalFailed ? NcrSeverity::CRITICAL : NcrSeverity::MAJOR,
                description: $failedUnits.' of '.$inspection->sample_size.' sampled units out of tolerance',
                inspectionId: $inspection->id,
                productId: $inspection->product_id,
                lotId: $inspection->lot_id,
                lotCode: $inspection->lot_code,
                serialNumber: $inspection->serial_number,
                supplierId: $inspection->supplier_id,
                customerId: $inspection->customer_id,
                quantity: (float) $inspection->lot_quantity,
                unitCost: $this->unitCost($inspection->product_id),
                actorId: $actorId,
            ));
            $inspection->forceFill(['ncr_id' => $ncr->id])->save();
        }

        $this->ledger->record('QI_INSPECTION_COMPLETED', $inspection, ['result' => $inspection->result, 'failed_units' => $failedUnits, 'sample_size' => $inspection->sample_size]);
    }

    private function sourceOf(QiInspection $inspection): NcrSource
    {
        return $inspection->trigger_stage === TriggerStage::INBOUND_GOODS_RECEIPT->value ? NcrSource::SUPPLIER_DEFECT : NcrSource::INTERNAL_PRODUCTION;
    }

    private function unitCost(?string $productId): float
    {
        return $productId === null ? 0.0 : (float) DB::table('products')->where('id', $productId)->value('cost_price');
    }

    private function releaseLot(QiInspection $inspection, ?string $actorId): void
    {
        if ($inspection->lot_id !== null && in_array($inspection->trigger_stage, self::HoldStages, true)) {
            $this->erp->releaseLot($inspection->lot_id, 'Inspection '.$inspection->number, $actorId);
        }
    }

    private function assertOpen(QiInspection $inspection): void
    {
        if (in_array($inspection->status, [InspectionStatus::COMPLETED->value, InspectionStatus::CANCELLED->value], true)) {
            throw QualityInspectionException::because('inspection_closed');
        }
    }
}
