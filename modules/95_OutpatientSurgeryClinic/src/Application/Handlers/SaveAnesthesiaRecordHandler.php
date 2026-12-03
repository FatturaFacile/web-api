<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use Modules\OutpatientSurgeryClinic\Application\Commands\SaveAnesthesiaRecordCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * Saves the digital anaesthesia chart (ASA class, technique, airway, the vital signs timeline and the notes). The chart is JSON that the model encrypts at
 * rest; a completed or cancelled procedure is closed to changes.
 */
final class SaveAnesthesiaRecordHandler
{
    public function __construct(private readonly ProcedureFinder $finder, private readonly ClinicalAuditTrail $audit) {}

    /**
     * @throws ClinicException procedure_not_found, procedure_locked
     */
    public function handle(SaveAnesthesiaRecordCommand $command): SurgicalProcedure
    {
        $procedure = $this->finder->find($command->procedureId);

        if (in_array($procedure->status, [ProcedureStatus::COMPLETED, ProcedureStatus::CANCELLED], true)) {
            throw ClinicException::because('procedure_locked', ['status' => $procedure->status->value]);
        }

        $procedure->update(['anesthesia_record' => json_encode($command->record, JSON_THROW_ON_ERROR)]);
        $this->audit->event('ANESTHESIA_RECORD_SAVED', $procedure, ['entries' => count((array) ($command->record['vitals'] ?? []))]);

        return $procedure->refresh();
    }
}
