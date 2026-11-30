<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Application\Commands\RescheduleProcedureCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\AvailabilityChecker;
use Modules\OutpatientSurgeryClinic\Application\Services\BookingPlanner;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Domain\Enums\KitStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * Moves a booking that has not started: the new time, room, bed, team or kit are checked like a new booking (the booking itself is not a conflict).
 */
final class RescheduleProcedureHandler
{
    public function __construct(
        private readonly ProcedureFinder $finder,
        private readonly BookingPlanner $planner,
        private readonly AvailabilityChecker $availability,
        private readonly ClinicalAuditTrail $audit,
    ) {}

    /**
     * @throws ClinicException procedure_not_found, procedure_locked, room_not_available, recovery_not_available, staff_not_available, kit_not_sterile, kit_not_available
     */
    public function handle(RescheduleProcedureCommand $command): SurgicalProcedure
    {
        return DB::transaction(function () use ($command): SurgicalProcedure {
            $procedure = $this->finder->find($command->procedureId, true);

            if (! in_array($procedure->status, [ProcedureStatus::SCHEDULED, ProcedureStatus::CHECKED_IN], true)) {
                throw ClinicException::because('procedure_locked', ['status' => $procedure->status->value]);
            }

            $current = [
                'operating_room_id' => $procedure->operating_room_id,
                'recovery_room_id' => $procedure->recovery_room_id,
                'lead_surgeon_id' => $procedure->lead_surgeon_id,
                'assistant_surgeon_id' => $procedure->assistant_surgeon_id,
                'anesthesiologist_id' => $procedure->anesthesiologist_id,
                'scrub_nurse_id' => $procedure->scrub_nurse_id,
                'sterile_instrument_kit_id' => $procedure->sterile_instrument_kit_id,
                'surgery_start_at' => $procedure->surgery_start_at->toIso8601String(),
                'duration_minutes' => $procedure->duration_minutes,
                'prep_minutes' => $procedure->prep_minutes,
                'recovery_minutes' => $procedure->recovery_minutes,
            ];
            $merged = array_merge($current, Arr::only($command->data, array_keys($current)));
            $oldKit = $procedure->sterile_instrument_kit_id;

            $plan = $this->planner->plan($merged);
            $this->availability->assertAvailable($plan['resources'], $plan['timeline'], (string) $procedure->id);

            $this->planner->apply($procedure, $plan);
            $procedure->save();

            if ($oldKit !== $procedure->sterile_instrument_kit_id) {
                if ($oldKit !== null) {
                    SterileInstrumentKit::query()->whereKey($oldKit)->where('status', KitStatus::RESERVED->value)->update(['status' => KitStatus::STERILE->value]);
                }

                if ($procedure->sterile_instrument_kit_id !== null) {
                    SterileInstrumentKit::query()->whereKey($procedure->sterile_instrument_kit_id)->where('status', KitStatus::STERILE->value)->update(['status' => KitStatus::RESERVED->value]);
                }
            }

            $this->audit->event('RESCHEDULED', $procedure, ['surgery_start_at' => $procedure->surgery_start_at->toIso8601String(), 'operating_room_id' => $procedure->operating_room_id]);

            return $procedure->refresh();
        });
    }
}
