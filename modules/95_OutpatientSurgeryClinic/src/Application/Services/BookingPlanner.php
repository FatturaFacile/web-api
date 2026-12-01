<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Services;

use Carbon\CarbonImmutable;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Domain\Services\ScheduleCalculator;
use Modules\OutpatientSurgeryClinic\Models\OperatingRoom;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * Turns the booking request into the resources and the timeline of the integrated booking: the turnover and the sanitisation intervals come from the
 * operating room, the preparation and the recovery stay from the request or the clinic defaults. Used by the booking, the move of a booking and the
 * availability preview, so the three always agree.
 */
final class BookingPlanner
{
    public function __construct(private readonly ScheduleCalculator $calculator, private readonly AvailabilityChecker $availability) {}

    /**
     * @param  array<string, mixed>  $data  operating_room_id, recovery_room_id, lead_surgeon_id, assistant_surgeon_id, anesthesiologist_id, scrub_nurse_id, sterile_instrument_kit_id, surgery_start_at, duration_minutes, prep_minutes, recovery_minutes
     * @return array{resources: array{operating_room_id: string, recovery_room_id: string|null, lead_surgeon_id: string, assistant_surgeon_id: string|null, anesthesiologist_id: string, scrub_nurse_id: string, sterile_instrument_kit_id: string|null}, timeline: array{prep_start_at: CarbonImmutable, surgery_start_at: CarbonImmutable, surgery_end_at: CarbonImmutable, blocked_until_at: CarbonImmutable, recovery_start_at: CarbonImmutable|null, recovery_end_at: CarbonImmutable|null}, minutes: array{prep: int, duration: int, turnover: int, sanitization: int, recovery: int}}
     *
     * @throws ClinicException room_type_mismatch
     */
    public function plan(array $data): array
    {
        $roomId = (string) $data['operating_room_id'];
        $room = OperatingRoom::query()->find($roomId);

        if ($room === null) {
            throw ClinicException::because('room_type_mismatch', ['resource' => 'operating_room']);
        }

        $prep = (int) ($data['prep_minutes'] ?? config('outpatient_surgery_clinic.scheduling.default_prep_minutes', 15));
        $duration = (int) $data['duration_minutes'];
        $recovery = ($data['recovery_room_id'] ?? null) === null ? 0 : (int) ($data['recovery_minutes'] ?? config('outpatient_surgery_clinic.scheduling.default_recovery_minutes', 60));

        $timeline = $this->calculator->timeline(
            CarbonImmutable::parse((string) $data['surgery_start_at']),
            $prep,
            $duration,
            $room->turnover_minutes,
            $room->sanitization_minutes,
            $recovery,
        );

        return [
            'resources' => [
                'operating_room_id' => $roomId,
                'recovery_room_id' => $this->nullable($data['recovery_room_id'] ?? null),
                'lead_surgeon_id' => (string) $data['lead_surgeon_id'],
                'assistant_surgeon_id' => $this->nullable($data['assistant_surgeon_id'] ?? null),
                'anesthesiologist_id' => (string) $data['anesthesiologist_id'],
                'scrub_nurse_id' => (string) $data['scrub_nurse_id'],
                'sterile_instrument_kit_id' => $this->nullable($data['sterile_instrument_kit_id'] ?? null),
            ],
            'timeline' => $timeline,
            'minutes' => ['prep' => $prep, 'duration' => $duration, 'turnover' => $room->turnover_minutes, 'sanitization' => $room->sanitization_minutes, 'recovery' => $recovery],
        ];
    }

    /**
     * Availability preview of a booking (nothing is saved): every conflict with the resource, the code and the procedure in the way.
     *
     * @param  array<string, mixed>  $data
     * @return array{available: bool, conflicts: list<array{resource: string, resource_id: string, code: string, procedure_id: string|null}>, timeline: array<string, string|null>}
     */
    public function preview(array $data, ?string $ignoreProcedureId = null): array
    {
        $plan = $this->plan($data);
        $conflicts = $this->availability->conflicts($plan['resources'], $plan['timeline'], $ignoreProcedureId);

        return [
            'available' => $conflicts === [],
            'conflicts' => $conflicts,
            'timeline' => array_map(static fn (?CarbonImmutable $moment): ?string => $moment?->toIso8601String(), $plan['timeline']),
        ];
    }

    /**
     * Applies a plan to a procedure model (not saved).
     *
     * @param  array{resources: array<string, string|null>, timeline: array<string, CarbonImmutable|null>, minutes: array<string, int>}  $plan
     */
    public function apply(SurgicalProcedure $procedure, array $plan): void
    {
        $procedure->fill($plan['resources'] + $plan['timeline'] + [
            'prep_minutes' => $plan['minutes']['prep'],
            'duration_minutes' => $plan['minutes']['duration'],
            'turnover_minutes' => $plan['minutes']['turnover'],
            'sanitization_minutes' => $plan['minutes']['sanitization'],
            'recovery_minutes' => $plan['minutes']['recovery'],
        ]);
    }

    private function nullable(mixed $value): ?string
    {
        return $value === null || $value === '' ? null : (string) $value;
    }
}
