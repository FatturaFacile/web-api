<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Application\Commands\AdvanceProcedureCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ChecklistStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\KitStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Domain\Services\ProcedureStateMachine;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;
use Modules\OutpatientSurgeryClinic\Models\WhoSafetyChecklist;

/**
 * Moves a procedure through the gated states that are not a checklist phase: the check-in of the patient (scheduled to checked in), the skin incision (needs
 * the Sign-In, the Time-Out and the initial counts) and the closure (needs the Sign-Out and the reconciled counts). The checklist phases move the procedure
 * themselves (see CompleteChecklistPhaseHandler).
 */
final class AdvanceProcedureHandler
{
    public function __construct(
        private readonly ProcedureFinder $finder,
        private readonly ProcedureStateMachine $machine,
        private readonly ClinicalAuditTrail $audit,
    ) {}

    /**
     * @throws ClinicException procedure_not_found, invalid_transition, sign_in_required, time_out_required, sign_out_required, counts_not_reconciled, initial_counts_required, target_unsupported
     */
    public function handle(AdvanceProcedureCommand $command): SurgicalProcedure
    {
        $target = ProcedureStatus::tryFrom($command->target);

        if (! in_array($target, [ProcedureStatus::CHECKED_IN, ProcedureStatus::IN_SURGERY, ProcedureStatus::COMPLETED], true)) {
            throw ClinicException::because('target_unsupported', ['target' => $command->target]);
        }

        return DB::transaction(function () use ($command, $target): SurgicalProcedure {
            $procedure = $this->finder->find($command->procedureId, true);
            $from = $procedure->status;

            $completed = WhoSafetyChecklist::query()->where('surgical_procedure_id', $procedure->id)->where('status', ChecklistStatus::COMPLETED->value)->pluck('phase')
                ->mapWithKeys(static fn ($phase): array => [($phase instanceof \BackedEnum ? $phase->value : (string) $phase) => true])->all();

            $this->machine->assertTransition($from, $target, $completed, $procedure->counts_reconciled);

            if ($target === ProcedureStatus::IN_SURGERY && ($procedure->gauze_count_initial === null || $procedure->instrument_count_initial === null)) {
                throw ClinicException::because('initial_counts_required');
            }

            $changes = ['status' => $target->value];

            if ($target === ProcedureStatus::IN_SURGERY) {
                $changes['incision_at'] = now();
            }

            if ($target === ProcedureStatus::COMPLETED) {
                $changes['closed_at'] = now();
            }

            $procedure->update($changes);
            $this->touchKit($procedure, $target);
            $this->audit->transition($procedure, $from->value, $target->value, ['at' => now()->toIso8601String()]);

            return $procedure->refresh();
        });
    }

    private function touchKit(SurgicalProcedure $procedure, ProcedureStatus $target): void
    {
        if ($procedure->sterile_instrument_kit_id === null) {
            return;
        }

        $status = match ($target) {
            ProcedureStatus::IN_SURGERY => KitStatus::IN_USE,
            ProcedureStatus::COMPLETED => KitStatus::CONTAMINATED,
            default => null,
        };

        if ($status !== null) {
            SterileInstrumentKit::query()->whereKey($procedure->sterile_instrument_kit_id)->update(['status' => $status->value]);
        }
    }
}
