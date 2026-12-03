<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Modules\OutpatientSurgeryClinic\Domain\Enums\KitStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\RoomType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\StaffRole;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Domain\Services\ScheduleCalculator;
use Modules\OutpatientSurgeryClinic\Models\ClinicStaffMember;
use Modules\OutpatientSurgeryClinic\Models\OperatingRoom;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * Conflict detection of the integrated booking: the operating room (preparation to turnover and sanitisation), the recovery bed, the four members of the team
 * (preparation to the end of the surgery) and the sterile kit (sterile, not used by another procedure, and given the time to be sterilised again). The
 * checker reports every conflict; the scheduling handler turns the first one into a domain error.
 */
final class AvailabilityChecker
{
    public function __construct(private readonly ScheduleCalculator $calculator) {}

    /**
     * @param  array{operating_room_id: string, recovery_room_id: string|null, lead_surgeon_id: string, assistant_surgeon_id: string|null, anesthesiologist_id: string, scrub_nurse_id: string, sterile_instrument_kit_id: string|null}  $resources
     * @param  array{prep_start_at: CarbonImmutable, surgery_start_at: CarbonImmutable, surgery_end_at: CarbonImmutable, blocked_until_at: CarbonImmutable, recovery_start_at: CarbonImmutable|null, recovery_end_at: CarbonImmutable|null}  $timeline
     * @return list<array{resource: string, resource_id: string, code: string, procedure_id: string|null}>
     */
    public function conflicts(array $resources, array $timeline, ?string $ignoreProcedureId = null): array
    {
        $conflicts = [];

        $room = OperatingRoom::query()->find($resources['operating_room_id']);

        if ($room === null || ! $room->is_active || $room->room_type !== RoomType::OPERATING_ROOM) {
            $conflicts[] = ['resource' => 'operating_room', 'resource_id' => $resources['operating_room_id'], 'code' => 'room_type_mismatch', 'procedure_id' => null];
        } else {
            foreach ($this->active($ignoreProcedureId)->where('operating_room_id', $room->id)->where('prep_start_at', '<', $timeline['blocked_until_at'])->where('blocked_until_at', '>', $timeline['prep_start_at'])->get(['id']) as $other) {
                $conflicts[] = ['resource' => 'operating_room', 'resource_id' => (string) $room->id, 'code' => 'room_not_available', 'procedure_id' => (string) $other->id];
            }
        }

        if ($resources['recovery_room_id'] !== null && $timeline['recovery_start_at'] !== null && $timeline['recovery_end_at'] !== null) {
            $bed = OperatingRoom::query()->find($resources['recovery_room_id']);

            if ($bed === null || ! $bed->is_active || $bed->room_type !== RoomType::RECOVERY_BED) {
                $conflicts[] = ['resource' => 'recovery_bed', 'resource_id' => $resources['recovery_room_id'], 'code' => 'room_type_mismatch', 'procedure_id' => null];
            } else {
                foreach ($this->active($ignoreProcedureId)->where('recovery_room_id', $bed->id)->where('recovery_start_at', '<', $timeline['recovery_end_at'])->where('recovery_end_at', '>', $timeline['recovery_start_at'])->get(['id']) as $other) {
                    $conflicts[] = ['resource' => 'recovery_bed', 'resource_id' => (string) $bed->id, 'code' => 'recovery_not_available', 'procedure_id' => (string) $other->id];
                }
            }
        }

        $expectedRoles = [
            'lead_surgeon_id' => [StaffRole::SURGEON],
            'assistant_surgeon_id' => [StaffRole::ASSISTANT_SURGEON, StaffRole::SURGEON],
            'anesthesiologist_id' => [StaffRole::ANESTHESIOLOGIST],
            'scrub_nurse_id' => [StaffRole::SCRUB_NURSE],
        ];

        foreach ($expectedRoles as $field => $roles) {
            $memberId = $resources[$field];

            if ($memberId === null) {
                continue;
            }

            $member = ClinicStaffMember::query()->find($memberId);

            if ($member === null || ! $member->is_active || ! in_array($member->role, $roles, true)) {
                $conflicts[] = ['resource' => $field, 'resource_id' => $memberId, 'code' => 'staff_role_mismatch', 'procedure_id' => null];

                continue;
            }

            $busy = $this->active($ignoreProcedureId)
                ->where(static function ($query) use ($memberId): void {
                    $query->where('lead_surgeon_id', $memberId)->orWhere('assistant_surgeon_id', $memberId)->orWhere('anesthesiologist_id', $memberId)->orWhere('scrub_nurse_id', $memberId);
                })
                ->where('prep_start_at', '<', $timeline['surgery_end_at'])
                ->where('surgery_end_at', '>', $timeline['prep_start_at'])
                ->get(['id']);

            foreach ($busy as $other) {
                $conflicts[] = ['resource' => $field, 'resource_id' => $memberId, 'code' => 'staff_not_available', 'procedure_id' => (string) $other->id];
            }
        }

        if ($resources['sterile_instrument_kit_id'] !== null) {
            array_push($conflicts, ...$this->kitConflicts($resources['sterile_instrument_kit_id'], $timeline, $ignoreProcedureId));
        }

        return $conflicts;
    }

    /**
     * @param  array{operating_room_id: string, recovery_room_id: string|null, lead_surgeon_id: string, assistant_surgeon_id: string|null, anesthesiologist_id: string, scrub_nurse_id: string, sterile_instrument_kit_id: string|null}  $resources
     * @param  array{prep_start_at: CarbonImmutable, surgery_start_at: CarbonImmutable, surgery_end_at: CarbonImmutable, blocked_until_at: CarbonImmutable, recovery_start_at: CarbonImmutable|null, recovery_end_at: CarbonImmutable|null}  $timeline
     *
     * @throws ClinicException room_type_mismatch, room_not_available, recovery_not_available, staff_role_mismatch, staff_not_available, kit_not_sterile, kit_not_available
     */
    public function assertAvailable(array $resources, array $timeline, ?string $ignoreProcedureId = null): void
    {
        $conflicts = $this->conflicts($resources, $timeline, $ignoreProcedureId);

        if ($conflicts !== []) {
            throw ClinicException::because($conflicts[0]['code'], ['resource' => $conflicts[0]['resource'], 'conflicts' => count($conflicts)]);
        }
    }

    /**
     * @param  array{prep_start_at: CarbonImmutable, surgery_start_at: CarbonImmutable, surgery_end_at: CarbonImmutable, blocked_until_at: CarbonImmutable, recovery_start_at: CarbonImmutable|null, recovery_end_at: CarbonImmutable|null}  $timeline
     * @return list<array{resource: string, resource_id: string, code: string, procedure_id: string|null}>
     */
    private function kitConflicts(string $kitId, array $timeline, ?string $ignoreProcedureId): array
    {
        $kit = SterileInstrumentKit::query()->find($kitId);

        if ($kit === null) {
            return [['resource' => 'kit', 'resource_id' => $kitId, 'code' => 'kit_not_sterile', 'procedure_id' => null]];
        }

        $conflicts = [];

        // The kit must be sterile at the time of the surgery: a kit that is contaminated or in the autoclave is not bookable, a booked kit keeps the
        // sterile state of its reservation (status "reserved" belongs to the procedure that holds it, checked below).
        $sterile = $kit->status === KitStatus::STERILE || $kit->status === KitStatus::RESERVED || $kit->status === KitStatus::IN_USE;

        if (! $sterile || ($kit->sterile_until !== null && $kit->sterile_until->lt($timeline['surgery_end_at']))) {
            $conflicts[] = ['resource' => 'kit', 'resource_id' => $kitId, 'code' => 'kit_not_sterile', 'procedure_id' => null];
        }

        $turnover = (int) config('outpatient_surgery_clinic.scheduling.kit_turnaround_minutes', 90);
        $start = $timeline['prep_start_at'];
        $end = $timeline['blocked_until_at']->addMinutes($turnover);

        $others = $this->active($ignoreProcedureId)
            ->where('sterile_instrument_kit_id', $kitId)
            ->where('prep_start_at', '<', $end->addMinutes($turnover))
            ->where('blocked_until_at', '>', $start->subMinutes($turnover))
            ->get(['id', 'prep_start_at', 'blocked_until_at']);

        foreach ($others as $other) {
            $otherEnd = CarbonImmutable::instance($other->blocked_until_at)->addMinutes($turnover);

            if ($this->calculator->overlaps($start, $end, CarbonImmutable::instance($other->prep_start_at), $otherEnd)) {
                $conflicts[] = ['resource' => 'kit', 'resource_id' => $kitId, 'code' => 'kit_not_available', 'procedure_id' => (string) $other->id];
            }
        }

        return $conflicts;
    }

    /**
     * @return Builder<SurgicalProcedure>
     */
    private function active(?string $ignoreProcedureId)
    {
        return SurgicalProcedure::query()
            ->where('status', '!=', ProcedureStatus::CANCELLED->value)
            ->when($ignoreProcedureId !== null, static fn ($query) => $query->where('id', '!=', $ignoreProcedureId));
    }
}
