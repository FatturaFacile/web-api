<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use DateTimeImmutable;
use Illuminate\Support\Facades\DB;
use Modules\EquineVertical\Application\Commands\RecordMareFollicularExamAndInseminationCommand;
use Modules\EquineVertical\Application\Services\ExpenseRecorder;
use Modules\EquineVertical\Domain\Enums\AiType;
use Modules\EquineVertical\Domain\Enums\BreedingContractType;
use Modules\EquineVertical\Domain\Enums\ExpenseSource;
use Modules\EquineVertical\Domain\Enums\LfgStatus;
use Modules\EquineVertical\Domain\Enums\Sex;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Domain\Services\PregnancyCheckPlanner;
use Modules\EquineVertical\Models\FollicularExam;
use Modules\EquineVertical\Models\PatientDossier;
use Modules\EquineVertical\Models\ReproductionCycle;

/**
 * Mare reproduction: breeding cycles with their contract (live foal guarantee at 48 hours, per dose, season), follicular ultrasounds, insemination with
 * the pregnancy checks at 14 / 28 / 45 days (twin alerts) and the foaling. The contract fee is queued as an unbilled expense when it falls due.
 */
final class ReproductionHandler
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly PregnancyCheckPlanner $planner,
        private readonly ExpenseRecorder $expenses,
        private readonly CryoHandler $cryo,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     *
     * @throws EquineException dossier_not_found, dossier_not_mare
     */
    public function createCycle(array $data): ReproductionCycle
    {
        return DB::transaction(function () use ($data): ReproductionCycle {
            $mare = PatientDossier::query()->find($data['mare_dossier_id']) ?? throw EquineException::because('dossier_not_found', [], 404);

            if ($mare->sex !== Sex::MARE) {
                throw EquineException::because('dossier_not_mare');
            }

            $contract = BreedingContractType::from((string) $data['contract_type']);
            $vat = isset($data['vat_rate']) ? (float) $data['vat_rate'] : $this->expenses->defaultVatRate($mare->jurisdiction);
            $fee = (float) ($data['contract_fee_net'] ?? 0);

            $cycle = ReproductionCycle::query()->create([
                'tenant_id' => (string) $this->tenantContext->getTenantId(),
                'mare_dossier_id' => (string) $mare->id,
                'stallion_dossier_id' => $data['stallion_dossier_id'] ?? null,
                'stallion_name' => $data['stallion_name'] ?? null,
                'stallion_ueln' => $data['stallion_ueln'] ?? null,
                'contract_type' => $contract->value,
                'season_year' => (int) $data['season_year'],
                'contract_fee_net' => $fee,
                'vat_rate' => $vat,
                'lfg_status' => ($contract === BreedingContractType::LIVE_FOAL_GUARANTEE_LFG_48H ? LfgStatus::PENDING : LfgStatus::NOT_APPLICABLE)->value,
            ]);

            if ($contract === BreedingContractType::SEASON_CONTRACT) {
                $this->expenses->record($mare, ExpenseSource::REPRODUCTION, 'SEASON_CONTRACT '.$cycle->season_year, now()->toDateString(), $fee, $vat, 'reproduction_cycle_season', (string) $cycle->id);
            }

            return $cycle->refresh();
        });
    }

    /**
     * @throws EquineException cycle_not_found, invalid_edema_grade, ai_type_required, frozen_straw_required, insufficient_straws, invalid_pregnancy_check_day, insemination_required
     */
    public function recordExam(RecordMareFollicularExamAndInseminationCommand $command): ReproductionCycle
    {
        if ($command->uterineEdemaGrade < 0 || $command->uterineEdemaGrade > (int) config('equine_vertical.reproduction.uterine_edema_max')) {
            throw EquineException::because('invalid_edema_grade');
        }

        return DB::transaction(function () use ($command): ReproductionCycle {
            $cycle = ReproductionCycle::query()->with('mare')->whereKey($command->cycleId)->lockForUpdate()->first() ?? throw EquineException::because('cycle_not_found', [], 404);

            FollicularExam::query()->create([
                'tenant_id' => (string) $this->tenantContext->getTenantId(),
                'cycle_id' => (string) $cycle->id,
                'examined_on' => $command->examinedOn,
                'left_ovary_follicle_mm' => $command->leftOvaryFollicleMm,
                'right_ovary_follicle_mm' => $command->rightOvaryFollicleMm,
                'uterine_edema_grade' => $command->uterineEdemaGrade,
                'ovulation_induction_drug' => $command->ovulationInductionDrug,
                'ovulation_induction_at' => $command->ovulationInductionAt,
                'inseminated' => $command->inseminated,
                'ai_type' => $command->aiType,
                'straw_id' => $command->strawId,
                'notes' => $command->notes,
            ]);

            if ($command->inseminated) {
                $this->inseminate($cycle, $command);
            }

            if ($command->pregnancyCheck !== null) {
                $this->recordPregnancyCheck($cycle, $command->pregnancyCheck, $command->examinedOn);
            }

            return $cycle->refresh()->load('exams');
        });
    }

    /**
     * Records the birth. For a live foal guarantee contract the fee is billable only when the foal is alive 48 hours after the birth.
     *
     * @throws EquineException cycle_not_found
     */
    public function recordFoaling(string $cycleId, string $foaledAt, bool $liveFoal, ?bool $aliveAt48h): ReproductionCycle
    {
        return DB::transaction(function () use ($cycleId, $foaledAt, $liveFoal, $aliveAt48h): ReproductionCycle {
            $cycle = ReproductionCycle::query()->with('mare')->whereKey($cycleId)->lockForUpdate()->first() ?? throw EquineException::because('cycle_not_found', [], 404);
            $birth = new DateTimeImmutable($foaledAt);
            $changes = ['foaled_at' => $birth->format('Y-m-d H:i:s'), 'live_foal' => $liveFoal, 'alive_at_48h' => $liveFoal ? $aliveAt48h : false];

            if ($cycle->contract_type === BreedingContractType::LIVE_FOAL_GUARANTEE_LFG_48H) {
                $changes['lfg_deadline_at'] = $birth->modify('+'.(int) config('equine_vertical.reproduction.lfg_hours').' hours')->format('Y-m-d H:i:s');
                $changes['lfg_status'] = match (true) {
                    ! $liveFoal, $aliveAt48h === false => LfgStatus::FAILED->value,
                    $aliveAt48h === true => LfgStatus::LIVE_FOAL_48H->value,
                    default => LfgStatus::PENDING->value,
                };
            }

            $cycle->update($changes);

            if (($changes['lfg_status'] ?? null) === LfgStatus::LIVE_FOAL_48H->value) {
                $this->expenses->record($cycle->mare, ExpenseSource::REPRODUCTION, 'LFG_48H '.$cycle->season_year, $birth->format('Y-m-d'), (float) $cycle->contract_fee_net, (float) $cycle->vat_rate, 'reproduction_cycle_lfg', (string) $cycle->id);
            }

            return $cycle->refresh();
        });
    }

    private function inseminate(ReproductionCycle $cycle, RecordMareFollicularExamAndInseminationCommand $command): void
    {
        if ($command->aiType === null) {
            throw EquineException::because('ai_type_required');
        }

        $type = AiType::from($command->aiType);

        if ($type === AiType::FROZEN) {
            if ($command->strawId === null) {
                throw EquineException::because('frozen_straw_required');
            }

            $this->cryo->useForInsemination($command->strawId);
        }

        $at = new DateTimeImmutable($command->inseminationAt ?? $command->examinedOn.' 12:00:00');
        $cycle->update([
            'insemination_at' => $at->format('Y-m-d H:i:s'),
            'ai_type' => $type->value,
            'pregnancy_checks' => $this->planner->schedule($at),
        ]);

        if ($cycle->contract_type === BreedingContractType::PER_DOSE) {
            $this->expenses->record($cycle->mare, ExpenseSource::REPRODUCTION, 'PER_DOSE '.$type->value.' '.$at->format('Y-m-d'), $at->format('Y-m-d'), (float) $cycle->contract_fee_net, (float) $cycle->vat_rate, 'reproduction_cycle_dose', $cycle->id.':'.$at->format('YmdHi'));
        }
    }

    /**
     * @param  array{day: int, positive: bool|null, twins: bool|null, twin_reduction: bool|null}  $check
     */
    private function recordPregnancyCheck(ReproductionCycle $cycle, array $check, string $examinedOn): void
    {
        $checks = $cycle->pregnancy_checks ?? [];

        if ($checks === []) {
            throw EquineException::because('insemination_required');
        }

        $found = false;

        foreach ($checks as $index => $row) {
            if ((int) $row['day'] === $check['day']) {
                $checks[$index] = [...$row, 'performed_on' => $examinedOn, 'positive' => $check['positive'], 'twins' => $check['twins'], 'twin_reduction' => $check['twin_reduction']];
                $found = true;
            }
        }

        if (! $found) {
            throw EquineException::because('invalid_pregnancy_check_day');
        }

        $cycle->update(['pregnancy_checks' => $checks]);
    }
}
