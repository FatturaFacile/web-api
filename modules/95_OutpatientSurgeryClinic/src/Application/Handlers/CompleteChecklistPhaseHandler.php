<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Application\Commands\CompleteChecklistPhaseCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ChecklistPhase;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ChecklistStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Domain\Services\ProcedureStateMachine;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;
use Modules\OutpatientSurgeryClinic\Models\WhoSafetyChecklist;

/**
 * Signs a phase of the WHO Surgical Safety Checklist: Sign-In before the anaesthesia, Time-Out before the skin incision, Sign-Out before the patient leaves
 * the room. The phase is signed in order (the procedure must stand in the state that precedes it), every mandatory item must be ticked, and the Sign-Out
 * also needs the final counts to match the initial ones. The signature is a hash of the phase, the answers, the user and the moment, kept on the record.
 */
final class CompleteChecklistPhaseHandler
{
    public function __construct(
        private readonly ProcedureFinder $finder,
        private readonly ProcedureStateMachine $machine,
        private readonly ClinicalAuditTrail $audit,
    ) {}

    /**
     * @throws ClinicException procedure_not_found, checklist_phase_out_of_order, checklist_already_completed, checklist_mandatory_items, counts_not_reconciled, checklist_item_unknown
     */
    public function handle(CompleteChecklistPhaseCommand $command): SurgicalProcedure
    {
        $phase = ChecklistPhase::from($command->phase);

        return DB::transaction(function () use ($command, $phase): SurgicalProcedure {
            $procedure = $this->finder->find($command->procedureId, true);
            $checklist = WhoSafetyChecklist::query()->where('surgical_procedure_id', $procedure->id)->where('phase', $phase->value)->lockForUpdate()->first();

            if ($checklist === null) {
                throw ClinicException::because('procedure_not_found', [], 404);
            }

            if ($checklist->status === ChecklistStatus::COMPLETED) {
                throw ClinicException::because('checklist_already_completed', ['phase' => $phase->value]);
            }

            if ($procedure->status !== $this->machine->statusBeforePhase($phase)) {
                throw ClinicException::because('checklist_phase_out_of_order', ['phase' => $phase->value, 'status' => $procedure->status->value]);
            }

            $answers = collect($command->items)->keyBy('key');
            $known = collect($checklist->items)->pluck('key')->all();

            foreach ($answers->keys() as $key) {
                if (! in_array($key, $known, true)) {
                    throw ClinicException::because('checklist_item_unknown', ['item' => (string) $key]);
                }
            }

            $items = array_map(static function (array $item) use ($answers): array {
                $answer = $answers->get($item['key']);

                return [
                    'key' => $item['key'],
                    'mandatory' => $item['mandatory'],
                    'checked' => (bool) ($answer['checked'] ?? $item['checked']),
                    'note' => $answer['note'] ?? $item['note'],
                ];
            }, $checklist->items);

            $missing = array_values(array_map(static fn (array $item): string => $item['key'], array_filter($items, static fn (array $item): bool => $item['mandatory'] && ! $item['checked'])));

            if ($missing !== []) {
                throw ClinicException::because('checklist_mandatory_items', ['missing' => implode(',', $missing), 'count' => count($missing)]);
            }

            if ($phase === ChecklistPhase::SIGN_OUT && ! $procedure->counts_reconciled) {
                throw ClinicException::because('counts_not_reconciled');
            }

            $signedAt = now();
            $checklist->update([
                'items' => $items,
                'status' => ChecklistStatus::COMPLETED->value,
                'completed_at' => $signedAt,
                'signed_by' => $command->userId,
                'signature_hash' => hash('sha256', implode('|', [$procedure->id, $phase->value, json_encode($items), (string) $command->userId, $signedAt->toIso8601String()])),
            ]);

            $from = $procedure->status;
            $to = $this->machine->statusAfterPhase($phase);
            $procedure->update(['status' => $to->value]);

            $this->audit->transition($procedure, $from->value, $to->value, ['checklist_phase' => $phase->value, 'signature_hash' => $checklist->signature_hash]);

            return $procedure->refresh();
        });
    }
}
