<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Application\Commands\CancelProcedureCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Domain\Enums\KitStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Domain\Services\ProcedureStateMachine;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * Cancels a procedure before the incision: the room, the bed, the team and the kit are released.
 */
final class CancelProcedureHandler
{
    public function __construct(
        private readonly ProcedureFinder $finder,
        private readonly ProcedureStateMachine $machine,
        private readonly ClinicalAuditTrail $audit,
    ) {}

    /**
     * @throws ClinicException procedure_not_found, invalid_transition
     */
    public function handle(CancelProcedureCommand $command): SurgicalProcedure
    {
        return DB::transaction(function () use ($command): SurgicalProcedure {
            $procedure = $this->finder->find($command->procedureId, true);
            $from = $procedure->status;

            $this->machine->assertTransition($from, ProcedureStatus::CANCELLED);

            $procedure->update(['status' => ProcedureStatus::CANCELLED->value]);

            if ($procedure->sterile_instrument_kit_id !== null) {
                SterileInstrumentKit::query()->whereKey($procedure->sterile_instrument_kit_id)->where('status', KitStatus::RESERVED->value)->update(['status' => KitStatus::STERILE->value]);
            }

            $this->audit->transition($procedure, $from->value, ProcedureStatus::CANCELLED->value, ['reason' => $command->reason]);

            return $procedure->refresh();
        });
    }
}
