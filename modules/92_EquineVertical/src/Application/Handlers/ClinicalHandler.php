<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonInterface;
use Illuminate\Support\Facades\DB;
use Modules\EquineVertical\Application\Commands\CompletePrePurchaseExamPpeCommand;
use Modules\EquineVertical\Application\Commands\RecordEquineClinicalVisitCommand;
use Modules\EquineVertical\Application\Services\ExpenseRecorder;
use Modules\EquineVertical\Domain\Enums\ExpenseSource;
use Modules\EquineVertical\Domain\Enums\HospitalizationStatus;
use Modules\EquineVertical\Domain\Enums\Limb;
use Modules\EquineVertical\Domain\Enums\PpeStage;
use Modules\EquineVertical\Domain\Enums\PpeStatus;
use Modules\EquineVertical\Domain\Enums\PpeSuitability;
use Modules\EquineVertical\Domain\Enums\VisitType;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Domain\Services\PpeProtocol;
use Modules\EquineVertical\Models\ClinicalVisit;
use Modules\EquineVertical\Models\PatientDossier;
use Modules\EquineVertical\Models\PpeExam;

/**
 * Clinical visits (ambulatory, colic surgery hospitalization, lameness exams with AAEP grades, dentistry) and the 5 stage pre-purchase examination
 * with its signed legal report.
 */
final class ClinicalHandler
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly PpeProtocol $protocol,
        private readonly ExpenseRecorder $expenses,
    ) {}

    /**
     * @throws EquineException dossier_not_found, invalid_lameness, hospitalization_dates_required
     */
    public function recordVisit(RecordEquineClinicalVisitCommand $command): ClinicalVisit
    {
        $status = HospitalizationStatus::from($command->hospitalizationStatus);
        $this->assertLameness($command->lameness);
        $this->assertHospitalization($status, $command);

        return DB::transaction(function () use ($command, $status): ClinicalVisit {
            $dossier = PatientDossier::query()->whereKey($command->dossierId)->lockForUpdate()->first() ?? throw EquineException::because('dossier_not_found', [], 404);
            $type = VisitType::from($command->visitType);
            $vat = $command->vatRate ?? $this->expenses->defaultVatRate($dossier->jurisdiction);

            $visit = ClinicalVisit::query()->create([
                'tenant_id' => (string) $this->tenantContext->getTenantId(),
                'dossier_id' => (string) $dossier->id,
                'visit_type' => $type->value,
                'visited_at' => $command->visitedAt,
                'veterinarian_name' => $command->veterinarianName,
                'clinical_notes' => $command->clinicalNotes,
                'lameness' => $command->lameness,
                'hospitalization_status' => $status->value,
                'admitted_at' => $command->admittedAt,
                'discharged_at' => $command->dischargedAt,
                'discharge_summary' => $command->dischargeSummary,
                'fee_net' => round($command->feeNet, 2),
                'vat_rate' => $vat,
                'created_by' => $command->userId,
            ]);

            if ($type === VisitType::DENTISTRY) {
                $dossier->update(['next_dentistry_due_date' => $visit->visited_at->copy()->addMonths((int) config('equine_vertical.compliance.dentistry_interval_months'))->toDateString()]);
            }

            $this->expenses->record($dossier, ExpenseSource::VETERINARY, $type->value.' '.$visit->visited_at->toDateString(), $visit->visited_at->toDateString(), $command->feeNet, $vat, 'clinical_visit', (string) $visit->id);

            return $visit->refresh();
        });
    }

    /**
     * Saves the stages entered so far (any subset); a signed examination can no longer change.
     *
     * @param  array<string, mixed>  $data  buyer_name, buyer_contact_id, insurance_notes and the stage_* objects
     *
     * @throws EquineException visit_not_found, visit_not_ppe, ppe_already_signed
     */
    public function savePpe(string $visitId, array $data): PpeExam
    {
        return DB::transaction(function () use ($visitId, $data): PpeExam {
            $visit = ClinicalVisit::query()->whereKey($visitId)->lockForUpdate()->first() ?? throw EquineException::because('visit_not_found', [], 404);

            if ($visit->visit_type !== VisitType::PRE_PURCHASE_EXAM_PPE) {
                throw EquineException::because('visit_not_ppe');
            }

            $ppe = PpeExam::query()->where('visit_id', $visit->id)->lockForUpdate()->first();

            if ($ppe !== null && $ppe->status === PpeStatus::COMPLETED) {
                throw EquineException::because('ppe_already_signed');
            }

            $values = array_intersect_key($data, array_flip(['buyer_name', 'buyer_contact_id', 'insurance_notes', ...PpeStage::values()]));

            if ($ppe === null) {
                return PpeExam::query()->create($values + [
                    'tenant_id' => (string) $this->tenantContext->getTenantId(),
                    'visit_id' => (string) $visit->id,
                    'dossier_id' => (string) $visit->dossier_id,
                    'status' => PpeStatus::DRAFT->value,
                ])->refresh();
            }

            $ppe->update($values);

            return $ppe->refresh();
        });
    }

    /**
     * @throws EquineException ppe_not_found, ppe_already_signed, ppe_stages_incomplete
     */
    public function completePpe(CompletePrePurchaseExamPpeCommand $command): PpeExam
    {
        return DB::transaction(function () use ($command): PpeExam {
            $ppe = PpeExam::query()->with('dossier')->whereKey($command->ppeId)->lockForUpdate()->first() ?? throw EquineException::because('ppe_not_found', [], 404);

            if ($ppe->status === PpeStatus::COMPLETED) {
                throw EquineException::because('ppe_already_signed');
            }

            $stages = [];

            foreach (PpeStage::values() as $key) {
                $stages[$key] = $ppe->{$key};
            }

            $missing = $this->protocol->incompleteStages($stages);

            if ($missing !== []) {
                throw EquineException::because('ppe_stages_incomplete', ['missing' => implode(',', $missing)]);
            }

            $suitability = PpeSuitability::from($command->suitability);
            $signedAt = now();
            $payload = $this->reportPayload($ppe, $stages, $suitability->value, $command->finalAssessment, $command->signedBy, $signedAt);
            $hash = hash('sha256', (string) json_encode($payload, JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_THROW_ON_ERROR));

            $ppe->update([
                'status' => PpeStatus::COMPLETED->value,
                'suitability' => $suitability->value,
                'final_assessment' => $command->finalAssessment,
                'signed_by' => $command->signedBy,
                'signed_at' => $signedAt,
                'report_hash' => $hash,
                'report_payload' => $payload + ['sha256' => $hash],
            ]);

            return $ppe->refresh();
        });
    }

    /**
     * The legal report of a pre-purchase examination. A signed examination returns the stored report with its SHA-256; a draft returns the same
     * layout built from the stages entered so far, without signature and hash, so the wizard can preview it.
     *
     * @return array<string, mixed>
     */
    public function report(PpeExam $ppe): array
    {
        if ($ppe->status === PpeStatus::COMPLETED && $ppe->report_payload !== null) {
            return $ppe->report_payload;
        }

        $stages = [];

        foreach (PpeStage::values() as $key) {
            $stages[$key] = $ppe->{$key};
        }

        return $this->reportPayload($ppe->loadMissing('dossier'), $stages, $ppe->suitability?->value, $ppe->final_assessment, $ppe->signed_by, $ppe->signed_at)
            + ['status' => PpeStatus::DRAFT->value, 'sha256' => null];
    }

    /**
     * @param  array<string, mixed>  $stages
     * @return array<string, mixed>
     */
    private function reportPayload(PpeExam $ppe, array $stages, ?string $suitability, ?string $assessment, ?string $signedBy, ?CarbonInterface $signedAt): array
    {
        $dossier = $ppe->dossier;
        $at = $signedAt ?? now();

        return [
            'reference' => 'PPE-'.$at->format('Ymd').'-'.strtoupper(substr((string) $ppe->id, -8)),
            'generated_at' => $at->toIso8601String(),
            'horse' => ['name' => $dossier->name, 'ueln_code' => $dossier->ueln_code, 'microchip_code' => $dossier->microchip_code, 'passport_number' => $dossier->passport_number],
            'buyer' => ['name' => $ppe->buyer_name, 'contact_id' => $ppe->buyer_contact_id, 'insurance_notes' => $ppe->insurance_notes],
            'stages' => $stages,
            'suitability' => $suitability,
            'final_assessment' => $assessment,
            'signed_by' => $signedBy,
            'signed_at' => $signedAt?->toIso8601String(),
        ];
    }

    /**
     * @param  array<string, int>|null  $lameness
     *
     * @throws EquineException invalid_lameness
     */
    private function assertLameness(?array $lameness): void
    {
        foreach ($lameness ?? [] as $limb => $grade) {
            if (Limb::tryFrom((string) $limb) === null || $grade < (int) config('equine_vertical.lameness.min') || $grade > (int) config('equine_vertical.lameness.max')) {
                throw EquineException::because('invalid_lameness');
            }
        }
    }

    /**
     * @throws EquineException hospitalization_dates_required
     */
    private function assertHospitalization(HospitalizationStatus $status, RecordEquineClinicalVisitCommand $command): void
    {
        if ($status === HospitalizationStatus::ADMITTED && $command->admittedAt === null) {
            throw EquineException::because('hospitalization_dates_required');
        }

        if ($status === HospitalizationStatus::DISCHARGED && ($command->admittedAt === null || $command->dischargedAt === null || $command->dischargedAt < $command->admittedAt)) {
            throw EquineException::because('hospitalization_dates_required');
        }
    }
}
