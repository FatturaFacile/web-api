<?php

declare(strict_types=1);

namespace Modules\Quality\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\Quality\Models\QmsAuditFinding;
use Modules\Quality\Models\QmsCapaAction;
use Modules\Quality\Models\QmsNonconformity;

/**
 * Life of a non-conformity: open, investigating, containment, root cause analysis, CAPA in progress, verification,
 * closed or cancelled.
 *
 * Closing rules (conservative, to be adapted by the quality manager of the company): every CAPA action must be verified
 * or cancelled, and a major or critical non-conformity needs a root cause and at least one verified corrective action.
 * A non-conformity raised from a manufacturing non-conformance only references it by id: the manufacturing record
 * is never changed from here.
 */
final readonly class NonconformityService
{
    /** Fields a creator or an editor can set, besides the title, the source and the severity. */
    public const array EditableFields = [
        'title', 'description', 'severity', 'priority', 'department', 'due_date', 'owner_id', 'contact_id', 'containment_action', 'root_cause',
        'product_id', 'stock_lot_id', 'lot_number', 'purchase_order_id', 'sales_order_id', 'production_order_id', 'inspection_plan_id',
        'affected_quantity', 'blocked_quantity', 'containment_type', 'non_quality_cost', 'cost_currency',
    ];

    /** Manual workflow moves; closing and cancelling have their own operations. */
    public const array Transitions = [
        'open' => ['investigating', 'containment', 'rca_in_progress'],
        'investigating' => ['containment', 'rca_in_progress', 'capa_in_progress'],
        'containment' => ['rca_in_progress', 'capa_in_progress'],
        'rca_in_progress' => ['containment', 'capa_in_progress'],
        'capa_in_progress' => ['rca_in_progress', 'verification'],
        'verification' => ['capa_in_progress'],
    ];

    public function __construct(private QualityNumbers $numbers, private QualityLedger $ledger, private NonconformityTimeline $timeline) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(string $tenantId, array $data, ?string $actorId): QmsNonconformity
    {
        $this->assertManufacturingReference($tenantId, $data['mfg_non_conformance_id'] ?? null, (string) $data['source']);

        return DB::transaction(function () use ($tenantId, $data, $actorId): QmsNonconformity {
            $nonconformity = QmsNonconformity::create([
                'tenant_id' => $tenantId,
                'number' => $this->numbers->next('qms_nonconformities', 'NC', $tenantId),
                'source' => $data['source'],
                'severity' => $data['severity'] ?? 'minor',
                'status' => 'open',
                'detected_at' => $data['detected_at'] ?? now()->toDateString(),
                'detected_by' => $this->uuidOrNull($actorId),
                'mfg_non_conformance_id' => $data['mfg_non_conformance_id'] ?? null,
                'audit_finding_id' => $data['audit_finding_id'] ?? null,
                'priority' => $data['priority'] ?? 'medium',
                ...array_intersect_key($data, array_flip(array_diff(self::EditableFields, ['severity', 'priority', 'root_cause']))),
            ]);

            $this->ledger->record('QMS_NONCONFORMITY_RAISED', $nonconformity, ['source' => $nonconformity->source, 'severity' => $nonconformity->severity]);
            $this->timeline->record($nonconformity, 'raised', $actorId, ['source' => $nonconformity->source, 'severity' => $nonconformity->severity], null, 'open');

            return $nonconformity;
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(QmsNonconformity $nonconformity, array $data, ?string $actorId = null): QmsNonconformity
    {
        $this->assertOpen($nonconformity);
        $changes = array_intersect_key($data, array_flip(self::EditableFields));

        DB::transaction(function () use ($nonconformity, $changes, $actorId): void {
            $nonconformity->update($changes);
            $this->timeline->record($nonconformity, 'updated', $actorId, ['fields' => array_keys($changes)]);
        });

        return $nonconformity->refresh();
    }

    public function startInvestigation(QmsNonconformity $nonconformity, ?string $ownerId, ?string $actorId = null): QmsNonconformity
    {
        return $this->transition($nonconformity, ['open'], 'investigating', 'QMS_NONCONFORMITY_INVESTIGATING', static fn (): array => array_filter(['owner_id' => $ownerId], static fn (mixed $value): bool => $value !== null), $actorId);
    }

    /**
     * Moves an open non-conformity along the workflow (containment, root cause analysis, CAPA, verification).
     */
    public function advance(QmsNonconformity $nonconformity, string $to, ?string $notes, ?string $actorId): QmsNonconformity
    {
        return DB::transaction(function () use ($nonconformity, $to, $notes, $actorId): QmsNonconformity {
            $locked = QmsNonconformity::query()->whereKey($nonconformity->id)->lockForUpdate()->firstOrFail();
            $allowed = self::Transitions[$locked->status] ?? [];
            if (! in_array($to, $allowed, true)) {
                throw ValidationException::withMessages(['to' => [__('quality_ncr.errors.transition_not_allowed', ['from' => $locked->status, 'to' => $to])]]);
            }

            if ($to === 'verification') {
                $this->assertActionsImplemented($locked);
            }

            $from = $locked->status;
            $locked->update(['status' => $to]);
            $this->ledger->record('QMS_NONCONFORMITY_'.strtoupper($to), $locked, ['from' => $from, 'to' => $to]);
            $this->timeline->record($locked, 'status_changed', $actorId, array_filter(['notes' => $notes]), $from, $to);

            return $locked->refresh();
        });
    }

    /**
     * Records that the immediate containment (quarantine, rework, scrap...) was carried out.
     */
    public function completeContainment(QmsNonconformity $nonconformity, ?string $actorId): QmsNonconformity
    {
        $this->assertOpen($nonconformity);
        if (blank($nonconformity->containment_action) && blank($nonconformity->containment_type)) {
            throw ValidationException::withMessages(['containment_action' => [__('quality_ncr.errors.containment_missing')]]);
        }

        DB::transaction(function () use ($nonconformity, $actorId): void {
            $nonconformity->update(['containment_completed_at' => now()]);
            $this->ledger->record('QMS_NONCONFORMITY_CONTAINED', $nonconformity, ['type' => $nonconformity->containment_type]);
            $this->timeline->record($nonconformity, 'containment_completed', $actorId, array_filter(['type' => $nonconformity->containment_type]));
        });

        return $nonconformity->refresh();
    }

    public function close(QmsNonconformity $nonconformity, ?string $closureNotes, ?string $actorId): QmsNonconformity
    {
        return DB::transaction(function () use ($nonconformity, $closureNotes, $actorId): QmsNonconformity {
            $locked = QmsNonconformity::query()->whereKey($nonconformity->id)->lockForUpdate()->firstOrFail();
            $this->assertOpen($locked);

            $actions = QmsCapaAction::query()->where('nonconformity_id', $locked->id)->get();
            $unsettled = $actions->reject(static fn (QmsCapaAction $action): bool => in_array($action->status, QmsCapaAction::SettledStatuses, true));
            if ($unsettled->isNotEmpty()) {
                throw ValidationException::withMessages(['status' => [__('quality_errors.nonconformity.actions_unsettled', ['numbers' => $unsettled->pluck('number')->implode(', ')])]]);
            }

            if (in_array($locked->severity, ['major', 'critical'], true)) {
                if (blank($locked->root_cause)) {
                    throw ValidationException::withMessages(['root_cause' => [__('quality_errors.nonconformity.root_cause_required')]]);
                }

                if (! $actions->contains(static fn (QmsCapaAction $action): bool => $action->status === 'verified' && $action->type === 'corrective')) {
                    throw ValidationException::withMessages(['status' => [__('quality_errors.nonconformity.verified_action_required')]]);
                }
            }

            $from = $locked->status;
            $locked->update(['status' => 'closed', 'closed_at' => now(), 'closed_by' => $this->uuidOrNull($actorId), 'closure_notes' => $closureNotes]);
            QmsAuditFinding::query()->where('nonconformity_id', $locked->id)->update(['status' => 'closed']);
            $this->ledger->record('QMS_NONCONFORMITY_CLOSED', $locked, ['capa_actions' => $actions->count()]);
            $this->timeline->record($locked, 'closed', $actorId, ['capa_actions' => $actions->count()], $from, 'closed');

            return $locked->refresh();
        });
    }

    public function cancel(QmsNonconformity $nonconformity, string $reason, ?string $actorId = null): QmsNonconformity
    {
        return $this->transition($nonconformity, QmsNonconformity::OpenStatuses, 'cancelled', 'QMS_NONCONFORMITY_CANCELLED', static fn (): array => ['closure_notes' => $reason, 'closed_at' => now()], $actorId);
    }

    /**
     * Moves a non-conformity to capa_in_progress when its first action is raised (called by the CAPA service).
     */
    public function markCapaInProgress(QmsNonconformity $nonconformity, ?string $actorId = null): void
    {
        if (in_array($nonconformity->status, ['open', 'investigating', 'containment', 'rca_in_progress'], true)) {
            $from = $nonconformity->status;
            $nonconformity->update(['status' => 'capa_in_progress']);
            $this->timeline->record($nonconformity, 'status_changed', $actorId, [], $from, 'capa_in_progress');
        }
    }

    /**
     * Moves a non-conformity to rca_in_progress when its first analysis is opened (called by the RCA service).
     */
    public function markRcaInProgress(QmsNonconformity $nonconformity, ?string $actorId = null): void
    {
        if (in_array($nonconformity->status, ['open', 'investigating', 'containment'], true)) {
            $from = $nonconformity->status;
            $nonconformity->update(['status' => 'rca_in_progress']);
            $this->timeline->record($nonconformity, 'status_changed', $actorId, [], $from, 'rca_in_progress');
        }
    }

    /**
     * @param  list<string>  $from
     * @param  callable(): array<string, mixed>  $extra
     */
    private function transition(QmsNonconformity $nonconformity, array $from, string $to, string $event, callable $extra, ?string $actorId): QmsNonconformity
    {
        return DB::transaction(function () use ($nonconformity, $from, $to, $event, $extra, $actorId): QmsNonconformity {
            $locked = QmsNonconformity::query()->whereKey($nonconformity->id)->lockForUpdate()->firstOrFail();
            if (! in_array($locked->status, $from, true)) {
                throw ValidationException::withMessages(['status' => [__('quality_errors.nonconformity.status_expected', ['status' => $locked->status, 'expected' => implode(' / ', $from)])]]);
            }

            $previous = $locked->status;
            $locked->update(['status' => $to, ...$extra()]);
            $this->ledger->record($event, $locked, ['to' => $to]);
            $this->timeline->record($locked, 'status_changed', $actorId, [], $previous, $to);

            return $locked->refresh();
        });
    }

    private function assertActionsImplemented(QmsNonconformity $nonconformity): void
    {
        $pending = QmsCapaAction::query()
            ->where('nonconformity_id', $nonconformity->id)
            ->whereIn('status', QmsCapaAction::OpenStatuses)
            ->pluck('number');

        if ($pending->isNotEmpty()) {
            throw ValidationException::withMessages(['to' => [__('quality_ncr.errors.actions_not_implemented', ['numbers' => $pending->implode(', ')])]]);
        }
    }

    private function assertOpen(QmsNonconformity $nonconformity): void
    {
        if (! $nonconformity->isOpen()) {
            throw ValidationException::withMessages(['status' => [__('quality_errors.nonconformity.locked', ['status' => $nonconformity->status])]]);
        }
    }

    private function assertManufacturingReference(string $tenantId, mixed $reference, string $source): void
    {
        if ($reference === null) {
            return;
        }

        if ($source !== 'manufacturing') {
            throw ValidationException::withMessages(['mfg_non_conformance_id' => [__('quality_errors.nonconformity.mfg_reference_source')]]);
        }

        $exists = DB::table('mfg_quality_non_conformances')->where('tenant_id', $tenantId)->where('id', $reference)->exists();
        if (! $exists) {
            throw ValidationException::withMessages(['mfg_non_conformance_id' => [__('quality_errors.nonconformity.mfg_not_found')]]);
        }
    }

    private function uuidOrNull(?string $id): ?string
    {
        return $id !== null && Str::isUuid($id) ? $id : null;
    }
}
