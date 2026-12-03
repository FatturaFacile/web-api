<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Application\Commands\RecordCountsCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * Gauze and instrument counts: the initial count before the incision, the final count at the closure. The final count reconciles with the initial one to
 * the unit; a mismatch is recorded (the team must resolve it, typically with an X-ray) and keeps the Sign-Out and the closure blocked.
 */
final class RecordCountsHandler
{
    public function __construct(private readonly ProcedureFinder $finder, private readonly ClinicalAuditTrail $audit) {}

    /**
     * @throws ClinicException procedure_not_found, counts_stage_invalid, initial_counts_required
     */
    public function handle(RecordCountsCommand $command): SurgicalProcedure
    {
        return DB::transaction(function () use ($command): SurgicalProcedure {
            $procedure = $this->finder->find($command->procedureId, true);

            if ($command->stage === 'initial') {
                if (! in_array($procedure->status, [ProcedureStatus::CHECKED_IN, ProcedureStatus::SIGNED_IN, ProcedureStatus::TIMED_OUT], true)) {
                    throw ClinicException::because('counts_stage_invalid', ['stage' => 'initial', 'status' => $procedure->status->value]);
                }

                $procedure->update([
                    'gauze_count_initial' => $command->gauze,
                    'instrument_count_initial' => $command->instruments,
                    'gauze_count_final' => null,
                    'instrument_count_final' => null,
                    'counts_reconciled' => false,
                ]);
            } else {
                if ($procedure->gauze_count_initial === null || $procedure->instrument_count_initial === null) {
                    throw ClinicException::because('initial_counts_required');
                }

                if (! in_array($procedure->status, [ProcedureStatus::IN_SURGERY, ProcedureStatus::SIGNED_OUT], true)) {
                    throw ClinicException::because('counts_stage_invalid', ['stage' => 'final', 'status' => $procedure->status->value]);
                }

                $reconciled = $command->gauze === $procedure->gauze_count_initial && $command->instruments === $procedure->instrument_count_initial;

                $procedure->update([
                    'gauze_count_final' => $command->gauze,
                    'instrument_count_final' => $command->instruments,
                    'counts_reconciled' => $reconciled,
                ]);

                $this->audit->event($reconciled ? 'COUNTS_RECONCILED' : 'COUNTS_MISMATCH', $procedure, [
                    'gauze_initial' => $procedure->gauze_count_initial, 'gauze_final' => $command->gauze,
                    'instruments_initial' => $procedure->instrument_count_initial, 'instruments_final' => $command->instruments,
                ]);
            }

            return $procedure->refresh();
        });
    }
}
