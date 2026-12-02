<?php

declare(strict_types=1);

namespace Modules\Quality\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\Quality\Models\QmsCapaAction;
use Modules\Quality\Models\QmsNonconformity;
use Modules\Quality\Models\QmsRcaAnalysis;

/**
 * Corrective and preventive actions: raised with an owner and a due date, started, completed, then checked for
 * effectiveness. A completed action is not finished until its effectiveness is verified: effective means verified,
 * not effective means ineffective, which blocks the closure of the non-conformity (a follow-up action can be raised
 * in the same step).
 *
 * Status mapping to the quality vocabulary: open = planned, in_progress = in progress, completed = implemented and
 * pending verification, verified = verified effective.
 */
final readonly class CapaService
{
    /** Days after completion when the effectiveness check is due if nothing else was planned. */
    public const int DefaultFollowUpDays = 30;

    public function __construct(
        private QualityNumbers $numbers,
        private QualityLedger $ledger,
        private NonconformityService $nonconformities,
        private NonconformityTimeline $timeline,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(string $tenantId, array $data, ?string $actorId = null): QmsCapaAction
    {
        return DB::transaction(function () use ($tenantId, $data, $actorId): QmsCapaAction {
            $nonconformity = null;
            if (isset($data['nonconformity_id'])) {
                $nonconformity = QmsNonconformity::query()->where('tenant_id', $tenantId)->lockForUpdate()->findOrFail($data['nonconformity_id']);
                if (! $nonconformity->isOpen()) {
                    throw ValidationException::withMessages(['nonconformity_id' => [__('quality_errors.capa.nonconformity_closed', ['status' => $nonconformity->status])]]);
                }
            }

            $this->assertAnalysisBelongs($tenantId, $data['root_cause_analysis_id'] ?? null, $nonconformity);

            $action = QmsCapaAction::create([
                'tenant_id' => $tenantId,
                'nonconformity_id' => $nonconformity?->id,
                'number' => $this->numbers->next('qms_capa_actions', 'CAPA', $tenantId),
                'type' => $data['type'] ?? 'corrective',
                'title' => $data['title'],
                'description' => $data['description'] ?? null,
                'owner_id' => $data['owner_id'],
                'due_date' => $data['due_date'],
                'effectiveness_check_due_date' => $data['effectiveness_check_due_date'] ?? null,
                'root_cause_analysis_id' => $data['root_cause_analysis_id'] ?? null,
                'follow_up_of_id' => $data['follow_up_of_id'] ?? null,
                'verification_criteria' => $data['verification_criteria'] ?? null,
                'verification_delay_days' => $data['verification_delay_days'] ?? null,
                'status' => 'open',
            ]);

            if ($nonconformity !== null) {
                $this->nonconformities->markCapaInProgress($nonconformity, $actorId);
            }

            $this->ledger->record('QMS_CAPA_RAISED', $action, ['type' => $action->type, 'due_date' => $action->due_date->toDateString()]);
            $this->timeline->record($nonconformity, 'capa_raised', $actorId, ['capa_action_id' => $action->id, 'number' => $action->number, 'type' => $action->type]);

            return $action;
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(QmsCapaAction $action, array $data): QmsCapaAction
    {
        if (! in_array($action->status, QmsCapaAction::OpenStatuses, true)) {
            throw ValidationException::withMessages(['status' => [__('quality_errors.capa.action_locked', ['status' => $action->status])]]);
        }

        $this->assertAnalysisBelongs((string) $action->tenant_id, $data['root_cause_analysis_id'] ?? null, $action->nonconformity);
        $action->update(array_intersect_key($data, array_flip([
            'title', 'description', 'owner_id', 'due_date', 'effectiveness_check_due_date', 'root_cause_analysis_id',
            'implementation_notes', 'verification_criteria', 'verification_delay_days',
        ])));

        return $action->refresh();
    }

    public function start(QmsCapaAction $action, ?string $actorId = null): QmsCapaAction
    {
        return $this->transition($action, ['open'], 'in_progress', 'QMS_CAPA_STARTED', [], $actorId);
    }

    /**
     * Records that the action was carried out; the effectiveness check date comes from the request, from the planned
     * verification delay or (when only a delay was planned) from the completion day.
     */
    public function complete(QmsCapaAction $action, ?string $actorId, ?string $effectivenessCheckDueDate = null, ?string $implementationNotes = null): QmsCapaAction
    {
        $checkDate = $effectivenessCheckDueDate
            ?? ($action->verification_delay_days !== null ? now()->addDays($action->verification_delay_days)->toDateString() : null)
            ?? $action->effectiveness_check_due_date?->toDateString();

        return $this->transition($action, ['open', 'in_progress'], 'completed', 'QMS_CAPA_COMPLETED', array_filter([
            'completed_at' => now(),
            'completed_by' => $this->uuidOrNull($actorId),
            'effectiveness_check_due_date' => $checkDate,
            'implementation_notes' => $implementationNotes,
        ], static fn (mixed $value): bool => $value !== null), $actorId);
    }

    /**
     * Plans (or moves) the delayed effectiveness check of a completed action.
     */
    public function scheduleVerification(QmsCapaAction $action, ?string $date, ?int $delayDays, ?string $criteria, ?string $actorId): QmsCapaAction
    {
        if (! in_array($action->status, ['open', 'in_progress', 'completed'], true)) {
            throw ValidationException::withMessages(['status' => [__('quality_errors.capa.action_locked', ['status' => $action->status])]]);
        }

        $base = $action->completed_at ?? now();
        $checkDate = $date ?? ($delayDays !== null ? $base->copy()->addDays($delayDays)->toDateString() : null);
        if ($checkDate === null) {
            throw ValidationException::withMessages(['effectiveness_check_due_date' => [__('quality_ncr.errors.verification_date_required')]]);
        }

        DB::transaction(function () use ($action, $checkDate, $delayDays, $criteria, $actorId): void {
            $action->update(array_filter([
                'effectiveness_check_due_date' => $checkDate,
                // The delay agreed when the action was planned stays the default of its follow-ups; a one-off move changes the date only.
                'verification_delay_days' => $action->verification_delay_days ?? $delayDays,
                'verification_criteria' => $criteria,
            ], static fn (mixed $value): bool => $value !== null));
            $this->ledger->record('QMS_CAPA_VERIFICATION_SCHEDULED', $action, ['due' => $checkDate]);
            $this->timeline->record($action->nonconformity, 'verification_scheduled', $actorId, ['capa_action_id' => $action->id, 'due' => $checkDate]);
        });

        return $action->refresh();
    }

    /**
     * Records the effectiveness check of a completed action. A not effective result optionally raises a follow-up action
     * and sends a non-conformity that was waiting for verification back to the CAPA phase.
     */
    public function verifyEffectiveness(QmsCapaAction $action, string $result, ?string $notes, ?string $actorId, bool $raiseFollowUp = false, ?string $followUpDueDate = null): QmsCapaAction
    {
        return DB::transaction(function () use ($action, $result, $notes, $actorId, $raiseFollowUp, $followUpDueDate): QmsCapaAction {
            $verified = $this->transition($action, ['completed'], $result === 'effective' ? 'verified' : 'ineffective', 'QMS_CAPA_EFFECTIVENESS_CHECKED', [
                'effectiveness_result' => $result,
                'effectiveness_notes' => $notes,
                'effectiveness_checked_at' => now(),
                'effectiveness_checked_by' => $this->uuidOrNull($actorId),
            ], $actorId);

            if ($result === 'not_effective') {
                $this->handleIneffective($verified, $raiseFollowUp, $followUpDueDate, $actorId);
            }

            return $verified->refresh();
        });
    }

    public function cancel(QmsCapaAction $action, ?string $actorId = null): QmsCapaAction
    {
        return $this->transition($action, ['open', 'in_progress', 'completed', 'ineffective'], 'cancelled', 'QMS_CAPA_CANCELLED', [], $actorId);
    }

    private function handleIneffective(QmsCapaAction $action, bool $raiseFollowUp, ?string $followUpDueDate, ?string $actorId): void
    {
        $nonconformity = $action->nonconformity;
        if ($nonconformity !== null && $nonconformity->status === 'verification') {
            $nonconformity->update(['status' => 'capa_in_progress']);
            $this->timeline->record($nonconformity, 'status_changed', $actorId, ['reason' => 'ineffective_capa'], 'verification', 'capa_in_progress');
        }

        if ($raiseFollowUp && ($nonconformity === null || $nonconformity->isOpen())) {
            $this->create((string) $action->tenant_id, [
                'nonconformity_id' => $nonconformity?->id,
                'type' => $action->type,
                'title' => __('quality_ncr.follow_up_title', ['title' => $action->title]),
                'description' => $action->effectiveness_notes,
                'owner_id' => $action->owner_id,
                'due_date' => $followUpDueDate ?? now()->addDays(self::DefaultFollowUpDays)->toDateString(),
                'root_cause_analysis_id' => $action->root_cause_analysis_id,
                'follow_up_of_id' => $action->id,
                'verification_criteria' => $action->verification_criteria,
                'verification_delay_days' => $action->verification_delay_days,
            ], $actorId);
        }
    }

    private function assertAnalysisBelongs(string $tenantId, mixed $analysisId, ?QmsNonconformity $nonconformity): void
    {
        if ($analysisId === null) {
            return;
        }

        $analysis = QmsRcaAnalysis::query()->where('tenant_id', $tenantId)->find($analysisId);
        if ($analysis === null || ($nonconformity !== null && $analysis->nonconformity_id !== $nonconformity->id)) {
            throw ValidationException::withMessages(['root_cause_analysis_id' => [__('quality_ncr.errors.analysis_other_nonconformity')]]);
        }
    }

    /**
     * @param  list<string>  $from
     * @param  array<string, mixed>  $changes
     */
    private function transition(QmsCapaAction $action, array $from, string $to, string $event, array $changes, ?string $actorId = null): QmsCapaAction
    {
        return DB::transaction(function () use ($action, $from, $to, $event, $changes, $actorId): QmsCapaAction {
            $locked = QmsCapaAction::query()->whereKey($action->id)->lockForUpdate()->firstOrFail();
            if (! in_array($locked->status, $from, true)) {
                throw ValidationException::withMessages(['status' => [__('quality_errors.capa.status_expected', ['status' => $locked->status, 'expected' => implode(' / ', $from)])]]);
            }

            $previous = $locked->status;
            $locked->update($changes + ['status' => $to]);
            $this->ledger->record($event, $locked, ['to' => $to, 'result' => $locked->effectiveness_result]);
            $this->timeline->record($locked->nonconformity, 'capa_'.$to, $actorId, ['capa_action_id' => $locked->id, 'number' => $locked->number, 'result' => $locked->effectiveness_result], $previous, $to);

            return $locked->refresh();
        });
    }

    private function uuidOrNull(?string $id): ?string
    {
        return $id !== null && Str::isUuid($id) ? $id : null;
    }
}
