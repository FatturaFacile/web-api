<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use App\Support\Database\TransactionLock;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Application\Commands\AdministerDrugCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Models\SurgicalDrugAdministration;

/**
 * Records a drug given during the procedure. A narcotic gets the next number of the gapless register of the company and must be witnessed by a second
 * member of the team (other than the one who gives it). Drugs are given after the Sign-In and until the closure.
 */
final class AdministerDrugHandler
{
    private const array FIELDS = ['drug_name', 'atc_code', 'lot_number', 'quantity', 'wasted_quantity', 'unit', 'route', 'is_narcotic', 'administered_by_id', 'witness_id'];

    public function __construct(private readonly ProcedureFinder $finder, private readonly ClinicalAuditTrail $audit) {}

    /**
     * @throws ClinicException procedure_not_found, drug_not_allowed_now, narcotic_witness_required, witness_must_differ
     */
    public function handle(AdministerDrugCommand $command): SurgicalDrugAdministration
    {
        return DB::transaction(function () use ($command): SurgicalDrugAdministration {
            $procedure = $this->finder->find($command->procedureId, true);

            if (! in_array($procedure->status, [ProcedureStatus::SIGNED_IN, ProcedureStatus::TIMED_OUT, ProcedureStatus::IN_SURGERY, ProcedureStatus::SIGNED_OUT], true)) {
                throw ClinicException::because('drug_not_allowed_now', ['status' => $procedure->status->value]);
            }

            $data = $command->data;
            $narcotic = (bool) ($data['is_narcotic'] ?? false);
            $witness = $data['witness_id'] ?? null;

            if ($narcotic && (bool) config('outpatient_surgery_clinic.narcotics.witness_required', true)) {
                if ($witness === null || $witness === '') {
                    throw ClinicException::because('narcotic_witness_required');
                }

                if ((string) $witness === (string) $data['administered_by_id']) {
                    throw ClinicException::because('witness_must_differ');
                }
            }

            $number = null;

            if ($narcotic) {
                // The register is gapless per company: concurrent narcotics queue on the lock.
                TransactionLock::acquire('narcotics_register_'.$procedure->tenant_id);
                $number = ((int) SurgicalDrugAdministration::query()->withoutGlobalScopes()->where('tenant_id', $procedure->tenant_id)->max('register_number')) + 1;
            }

            $drug = SurgicalDrugAdministration::query()->create(Arr::only($data, self::FIELDS) + [
                'tenant_id' => $procedure->tenant_id,
                'surgical_procedure_id' => $procedure->id,
                'is_narcotic' => $narcotic,
                'register_number' => $number,
                'administered_at' => $data['administered_at'] ?? now(),
            ]);

            $this->audit->event($narcotic ? 'NARCOTIC_ADMINISTERED' : 'DRUG_ADMINISTERED', $procedure, [
                'drug' => $drug->drug_name, 'quantity' => (string) $drug->quantity, 'unit' => $drug->unit, 'register_number' => $number, 'witness_id' => $witness,
            ]);

            return $drug->refresh();
        });
    }
}
