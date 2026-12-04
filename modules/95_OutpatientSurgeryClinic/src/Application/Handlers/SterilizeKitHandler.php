<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Application\Commands\SterilizeKitCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Domain\Enums\KitStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Models\KitSterilizationCycle;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;

/**
 * Records a sterilisation cycle of a kit: a passed cycle makes the kit sterile for the validity period of the clinic; a failed cycle leaves it
 * contaminated. A kit that is reserved or in use for a procedure cannot be sterilised.
 */
final class SterilizeKitHandler
{
    public function __construct(private readonly ClinicalAuditTrail $audit) {}

    /**
     * @throws ClinicException kit_not_found, kit_busy
     */
    public function handle(SterilizeKitCommand $command): KitSterilizationCycle
    {
        return DB::transaction(function () use ($command): KitSterilizationCycle {
            $kit = SterileInstrumentKit::query()->lockForUpdate()->find($command->kitId);

            if ($kit === null) {
                throw ClinicException::because('kit_not_found', [], 404);
            }

            if (in_array($kit->status, [KitStatus::RESERVED, KitStatus::IN_USE], true)) {
                throw ClinicException::because('kit_busy', ['status' => $kit->status->value]);
            }

            $data = $command->data;
            $started = isset($data['started_at']) ? now()->parse((string) $data['started_at']) : now();
            $duration = isset($data['duration_minutes']) ? (int) $data['duration_minutes'] : 45;
            $completed = isset($data['completed_at']) ? now()->parse((string) $data['completed_at']) : $started->copy()->addMinutes($duration);
            $passed = (bool) ($data['passed'] ?? true);

            $cycle = KitSterilizationCycle::query()->create(Arr::only($data, ['autoclave_ref', 'cycle_type', 'temperature_celsius', 'biological_indicator_lot']) + [
                'tenant_id' => $kit->tenant_id,
                'sterile_instrument_kit_id' => $kit->id,
                'duration_minutes' => $duration,
                'started_at' => $started,
                'completed_at' => $completed,
                'passed' => $passed,
                'operator_user_id' => $command->userId,
            ]);

            $kit->update($passed
                ? ['status' => KitStatus::STERILE->value, 'last_sterilized_at' => $completed, 'sterile_until' => $completed->copy()->addDays((int) config('outpatient_surgery_clinic.sterility.validity_days', 180))]
                : ['status' => KitStatus::CONTAMINATED->value]);

            $this->audit->event($passed ? 'KIT_STERILIZED' : 'KIT_STERILIZATION_FAILED', $kit, ['autoclave' => $cycle->autoclave_ref, 'cycle_type' => $cycle->cycle_type]);

            return $cycle->refresh();
        });
    }
}
