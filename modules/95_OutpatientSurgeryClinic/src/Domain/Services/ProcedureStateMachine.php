<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Services;

use Modules\OutpatientSurgeryClinic\Domain\Enums\ChecklistPhase;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;

/**
 * Safety gated life cycle of a surgical procedure (WHO Surgical Safety Checklist):
 * scheduled -> checked_in -> (Sign-In) signed_in -> (Time-Out) timed_out -> in_surgery (incision) -> (Sign-Out) signed_out -> completed.
 * The skin incision needs a completed Sign-In and Time-Out, the closure needs the Sign-Out and the reconciled counts.
 */
final class ProcedureStateMachine
{
    /** @var array<string, list<string>> */
    private const array TRANSITIONS = [
        'scheduled' => ['checked_in', 'cancelled'],
        'checked_in' => ['signed_in', 'cancelled'],
        'signed_in' => ['timed_out', 'cancelled'],
        'timed_out' => ['in_surgery'],
        'in_surgery' => ['signed_out'],
        'signed_out' => ['completed'],
        'completed' => [],
        'cancelled' => [],
    ];

    /** The status a procedure reaches when a checklist phase is completed. */
    public function statusAfterPhase(ChecklistPhase $phase): ProcedureStatus
    {
        return match ($phase) {
            ChecklistPhase::SIGN_IN => ProcedureStatus::SIGNED_IN,
            ChecklistPhase::TIME_OUT => ProcedureStatus::TIMED_OUT,
            ChecklistPhase::SIGN_OUT => ProcedureStatus::SIGNED_OUT,
        };
    }

    /** The status a procedure must have before the phase can be completed. */
    public function statusBeforePhase(ChecklistPhase $phase): ProcedureStatus
    {
        return match ($phase) {
            ChecklistPhase::SIGN_IN => ProcedureStatus::CHECKED_IN,
            ChecklistPhase::TIME_OUT => ProcedureStatus::SIGNED_IN,
            ChecklistPhase::SIGN_OUT => ProcedureStatus::IN_SURGERY,
        };
    }

    public function canTransition(ProcedureStatus $from, ProcedureStatus $to): bool
    {
        return in_array($to->value, self::TRANSITIONS[$from->value], true);
    }

    /**
     * @param  array<string, bool>  $completedPhases  phase value => completed
     *
     * @throws ClinicException invalid_transition, sign_in_required, time_out_required, sign_out_required, counts_not_reconciled
     */
    public function assertTransition(ProcedureStatus $from, ProcedureStatus $to, array $completedPhases = [], bool $countsReconciled = false): void
    {
        if (! $this->canTransition($from, $to)) {
            throw ClinicException::because('invalid_transition', ['from' => $from->value, 'to' => $to->value]);
        }

        if ($to === ProcedureStatus::IN_SURGERY) {
            if (! ($completedPhases[ChecklistPhase::SIGN_IN->value] ?? false)) {
                throw ClinicException::because('sign_in_required');
            }

            if (! ($completedPhases[ChecklistPhase::TIME_OUT->value] ?? false)) {
                throw ClinicException::because('time_out_required');
            }
        }

        if ($to === ProcedureStatus::COMPLETED) {
            if (! ($completedPhases[ChecklistPhase::SIGN_OUT->value] ?? false)) {
                throw ClinicException::because('sign_out_required');
            }

            if (! $countsReconciled) {
                throw ClinicException::because('counts_not_reconciled');
            }
        }
    }
}
