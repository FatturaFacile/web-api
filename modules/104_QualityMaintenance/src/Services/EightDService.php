<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services;

use Illuminate\Auth\Access\AuthorizationException;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\Quality\Models\QmsCapaAction;
use Modules\Quality\Models\QmsNonconformity;
use Modules\Quality\Services\CapaService;
use Modules\Quality\Services\NonconformityService;
use Modules\Quality\Services\QualityLedger;
use Modules\Quality\Services\QualityNumbers;
use Modules\QualityMaintenance\Models\EightDAction;
use Modules\QualityMaintenance\Models\EightDNcrLink;
use Modules\QualityMaintenance\Models\EightDReport;
use Modules\QualityMaintenance\Models\NcrDetail;
use Modules\QualityMaintenance\Services\Concerns\ScopedToTenant;

/**
 * 8D problem solving. The report moves through disciplines D1..D8: a discipline can only be left when its required data is complete.
 *
 *  D1 team leader; D2 what and how many; D3 at least one containment action; D4 at least one why and the escape point; D5 at least one corrective action;
 *  D6 every corrective action done with evidence; D7 non-empty prevention list; D8 sign-off and closure, reserved to members with the approve grant.
 *
 * Corrective and preventive actions are mirrored by a real CAPA action of the quality module (linked to the first open non-conformity of the report),
 * so the CAPA KPIs of the quality module count them. Closing the report closes its open non-conformities through NonconformityService::close, which refuses
 * while a CAPA action is unsettled (422, nothing is changed).
 */
final readonly class EightDService
{
    use ScopedToTenant;

    public function __construct(
        private QualityNumbers $numbers,
        private QualityLedger $ledger,
        private CapaService $capa,
        private NonconformityService $nonconformities,
        private QmcDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = EightDReport::query()->withCount('actions');

        foreach (['status', 'kind', 'origin', 'leader_id'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, $filters[$column]);
            }
        }

        if (! empty($filters['ncr_id'])) {
            $query->whereIn('id', EightDNcrLink::query()->select('eight_d_id')->where('ncr_id', $filters['ncr_id']));
        }

        if (! empty($filters['overdue'])) {
            $query->whereIn('status', EightDReport::ActiveStatuses)->whereDate('target_date', '<', now()->toDateString());
        }

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(number) LIKE ?', [$term])->orWhereRaw('LOWER(title) LIKE ?', [$term]));
        }

        $page = $query->orderByDesc('created_at')->paginate($perPage);
        $page->getCollection()->each(fn (EightDReport $report) => $this->attachNcrs($report));

        return $page;
    }

    public function find(string $id): EightDReport
    {
        return $this->hydrate(EightDReport::query()->findOrFail($id));
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $actorId): EightDReport
    {
        $tenantId = $this->tenantId();
        $ncrIds = array_values(array_unique($data['ncr_ids'] ?? []));
        $origin = $data['origin'] ?? ($ncrIds !== [] ? 'ncr' : 'other');

        if ($origin === 'ncr' && $ncrIds === []) {
            throw $this->dictionary->invalid('ncr_ids', 'eightd_ncr_required');
        }

        return DB::transaction(function () use ($data, $actorId, $tenantId, $ncrIds, $origin): EightDReport {
            $ncrs = $this->resolveNcrs($ncrIds);
            $leader = $data['leader_id'] ?? $this->uuidOrNull($actorId);
            $first = $ncrs->first();

            $report = EightDReport::create([
                'tenant_id' => $tenantId,
                'number' => $this->numbers->next('qmc_eight_d_reports', '8D', $tenantId),
                'title' => $data['title'] ?? ($first !== null ? mb_substr($first->number.' · '.$first->title, 0, 250) : ''),
                'origin' => $origin,
                'kind' => $data['kind'] ?? 'corrective',
                'current_discipline' => 1,
                'status' => 'open',
                'leader_id' => $leader,
                'target_date' => $data['target_date'] ?? null,
                'd1_team' => ['leader_id' => $leader, 'members' => []],
                'd2_problem' => $first !== null ? ['what' => $first->title, 'when' => $first->detected_at->toDateString(), 'why' => null, 'who' => null, 'where' => null, 'how' => $first->description, 'how_many' => null] : null,
                'opened_by' => $this->uuidOrNull($actorId),
            ]);

            $this->linkNcrs($report, $ncrs);
            $this->ledger->record('QMC_EIGHT_D_OPENED', $report, ['origin' => $origin, 'ncrs' => $ncrs->count()]);

            return $this->find((string) $report->id);
        });
    }

    /**
     * Opens the 8D of a non-conformity; an active 8D that already covers it is returned instead (the escalation is idempotent).
     *
     * @param  array<string, mixed>  $data
     */
    public function createFromNcr(QmsNonconformity $ncr, array $data, ?string $actorId): EightDReport
    {
        $existing = EightDReport::query()
            ->whereIn('status', EightDReport::ActiveStatuses)
            ->whereIn('id', EightDNcrLink::query()->select('eight_d_id')->where('ncr_id', $ncr->id))
            ->orderBy('created_at')
            ->first();

        if ($existing !== null) {
            return $this->hydrate($existing);
        }

        $report = $this->create(['origin' => 'ncr', 'ncr_ids' => [$ncr->id]] + $data, $actorId);

        NcrDetail::query()->where('ncr_id', $ncr->id)->where('extended_status', 'draft')->update(['extended_status' => 'open']);

        return $report;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(EightDReport $report, array $data): EightDReport
    {
        return DB::transaction(function () use ($report, $data): EightDReport {
            $locked = $this->lock($report);
            $this->assertActive($locked);

            $changes = array_intersect_key($data, array_flip(['title', 'kind', 'target_date']));

            if (array_key_exists('leader_id', $data)) {
                $changes['leader_id'] = $data['leader_id'];
                $changes['d1_team'] = [...($locked->d1_team ?? ['members' => []]), 'leader_id' => $data['leader_id']];
            }

            $locked->update($changes);

            if (array_key_exists('ncr_ids', $data)) {
                $ncrs = $this->resolveNcrs(array_values(array_unique($data['ncr_ids'])));

                if ($locked->origin === 'ncr' && $ncrs->isEmpty()) {
                    throw $this->dictionary->invalid('ncr_ids', 'eightd_ncr_required');
                }

                EightDNcrLink::query()->where('eight_d_id', $locked->id)->whereNotIn('ncr_id', $ncrs->pluck('id'))->forceDelete();
                $this->linkNcrs($locked, $ncrs);
            }

            return $this->find((string) $locked->id);
        });
    }

    /**
     * Saves the data of one discipline (the current one or an earlier one).
     *
     * @param  array<string, mixed>  $payload
     */
    public function saveDiscipline(EightDReport $report, int $discipline, array $payload): EightDReport
    {
        return DB::transaction(function () use ($report, $discipline, $payload): EightDReport {
            $locked = $this->lock($report);
            $this->assertActive($locked);

            if ($discipline > $locked->current_discipline) {
                throw $this->dictionary->invalid('discipline', 'eightd_discipline_not_reached', ['discipline' => $discipline, 'current' => $locked->current_discipline]);
            }

            $changes = match ($discipline) {
                1 => [
                    'd1_team' => ['leader_id' => $payload['leader_id'] ?? null, 'members' => array_values($payload['members'] ?? [])],
                    'leader_id' => $payload['leader_id'] ?? null,
                ],
                2 => ['d2_problem' => array_replace(array_fill_keys(['who', 'what', 'where', 'when', 'why', 'how', 'how_many'], null), array_intersect_key($payload, array_flip(['who', 'what', 'where', 'when', 'why', 'how', 'how_many'])))],
                3 => ['d3_containment' => [
                    'actions' => array_values($payload['actions'] ?? []),
                    'effectiveness_verified' => (bool) ($payload['effectiveness_verified'] ?? false),
                    'verified_at' => $payload['verified_at'] ?? null,
                ]],
                4 => ['d4_root_cause' => [
                    'why_chain' => array_values(array_filter(array_map(static fn (mixed $why): string => trim((string) $why), $payload['why_chain'] ?? []), static fn (string $why): bool => $why !== '')),
                    'ishikawa' => array_replace(array_fill_keys(['man', 'machine', 'material', 'method', 'measurement', 'environment'], []), $payload['ishikawa'] ?? []),
                    'escape_point' => $payload['escape_point'] ?? null,
                ]],
                5 => ['d5_notes' => $payload['notes'] ?? null],
                6 => ['d6_notes' => $payload['notes'] ?? null],
                7 => ['d7_prevention' => ['items' => array_values($payload['items'] ?? [])]],
                default => ['d8_closure' => [...($locked->d8_closure ?? []), 'recognition_notes' => $payload['recognition_notes'] ?? null]],
            };

            $locked->update($changes + ['status' => 'in_progress']);

            return $this->find((string) $locked->id);
        });
    }

    /**
     * Moves the report to the next discipline when the data of the current one is complete; reaching D8 needs the approve grant.
     */
    public function advance(EightDReport $report, bool $canApprove): EightDReport
    {
        return DB::transaction(function () use ($report, $canApprove): EightDReport {
            $locked = $this->lock($report);
            $this->assertActive($locked);

            $current = (int) $locked->current_discipline;

            if ($current >= 8) {
                throw $this->dictionary->invalid('discipline', 'eightd_last_discipline');
            }

            $this->assertDisciplineComplete($locked, $current);

            if ($current + 1 === 8 && ! $canApprove) {
                throw new AuthorizationException;
            }

            $locked->update(['current_discipline' => $current + 1, 'status' => 'in_progress']);
            $this->ledger->record('QMC_EIGHT_D_ADVANCED', $locked, ['from' => $current, 'to' => $current + 1]);

            return $this->find((string) $locked->id);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function addAction(EightDReport $report, array $data, ?string $actorId): EightDAction
    {
        return DB::transaction(function () use ($report, $data, $actorId): EightDAction {
            $locked = $this->lock($report);
            $this->assertActive($locked);

            $discipline = (int) $data['discipline'];
            $type = (string) $data['type'];

            if ($discipline > $locked->current_discipline) {
                throw $this->dictionary->invalid('discipline', 'eightd_discipline_not_reached', ['discipline' => $discipline, 'current' => $locked->current_discipline]);
            }

            if (($type === 'containment') !== ($discipline === 3)) {
                throw $this->dictionary->invalid('type', 'eightd_action_type_discipline', ['type' => $type, 'discipline' => $discipline]);
            }

            $action = EightDAction::create([
                'tenant_id' => $this->tenantId(),
                'eight_d_id' => $locked->id,
                'discipline' => $discipline,
                'type' => $type,
                'title' => $data['title'],
                'description' => $data['description'] ?? null,
                'assignee_id' => $data['assignee_id'] ?? null,
                'target_date' => $data['target_date'] ?? null,
                'status' => 'open',
                'created_by' => $this->uuidOrNull($actorId),
            ]);

            if (in_array($type, ['corrective', 'preventive'], true)) {
                $capa = $this->raiseCapa($locked, $action, $actorId);
                $action->update(['capa_action_id' => $capa->id]);
            }

            $locked->update(['status' => 'in_progress']);

            return $action->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateAction(EightDReport $report, EightDAction $action, array $data): EightDAction
    {
        return DB::transaction(function () use ($report, $action, $data): EightDAction {
            $this->assertActive($this->lock($report));
            $locked = $this->lockAction($report, $action);

            if (! in_array($locked->status, ['open', 'in_progress'], true)) {
                throw $this->dictionary->invalid('status', 'eightd_action_closed', ['status' => $locked->status]);
            }

            $locked->update(array_intersect_key($data, array_flip(['title', 'description', 'assignee_id', 'target_date', 'evidence_document_id', 'evidence_notes'])));
            $capa = $locked->capa_action_id !== null ? QmsCapaAction::query()->find($locked->capa_action_id) : null;

            if (($data['status'] ?? null) === 'in_progress' && $locked->status === 'open') {
                $locked->update(['status' => 'in_progress']);

                if ($capa !== null && $capa->status === 'open') {
                    $this->capa->start($capa);
                }
            }

            if (($data['status'] ?? null) === 'cancelled') {
                $locked->update(['status' => 'cancelled']);

                if ($capa !== null && ! in_array($capa->status, QmsCapaAction::SettledStatuses, true)) {
                    $this->capa->cancel($capa);
                }
            }

            if ($capa !== null && ($data['status'] ?? null) !== 'cancelled' && (isset($data['title']) || isset($data['description']) || isset($data['assignee_id']) || isset($data['target_date'])) && in_array($capa->status, QmsCapaAction::OpenStatuses, true)) {
                $this->capa->update($capa, array_filter([
                    'title' => $data['title'] ?? null,
                    'description' => $data['description'] ?? null,
                    'owner_id' => $data['assignee_id'] ?? null,
                    'due_date' => $data['target_date'] ?? null,
                ], static fn (mixed $value): bool => $value !== null));
            }

            return $locked->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function completeAction(EightDReport $report, EightDAction $action, array $data, ?string $actorId): EightDAction
    {
        return DB::transaction(function () use ($report, $action, $data, $actorId): EightDAction {
            $this->assertActive($this->lock($report));
            $locked = $this->lockAction($report, $action);

            if (! in_array($locked->status, ['open', 'in_progress'], true)) {
                throw $this->dictionary->invalid('status', 'eightd_action_closed', ['status' => $locked->status]);
            }

            $locked->update([
                'status' => 'done',
                'completed_at' => now(),
                'evidence_document_id' => $data['evidence_document_id'] ?? $locked->evidence_document_id,
                'evidence_notes' => $data['evidence_notes'] ?? $locked->evidence_notes,
            ]);

            $capa = $locked->capa_action_id !== null ? QmsCapaAction::query()->find($locked->capa_action_id) : null;

            if ($capa !== null && in_array($capa->status, QmsCapaAction::OpenStatuses, true)) {
                $this->capa->complete($capa, $actorId);
            }

            return $locked->refresh();
        });
    }

    /**
     * Records the effectiveness check: the completed CAPA actions are verified (or marked ineffective). A negative result sends the report back to D5.
     *
     * @param  array<string, mixed>  $data  result (effective|not_effective), notes
     */
    public function verifyEffectiveness(EightDReport $report, array $data, ?string $actorId): EightDReport
    {
        return DB::transaction(function () use ($report, $data, $actorId): EightDReport {
            $locked = $this->lock($report);

            if (! in_array($locked->status, ['open', 'in_progress', 'completed'], true)) {
                throw $this->dictionary->invalid('status', 'eightd_not_active', ['status' => $locked->status]);
            }

            $result = (string) $data['result'];

            if ($locked->status === 'completed' && $result !== 'effective') {
                throw $this->dictionary->invalid('result', 'eightd_closed_cannot_reopen');
            }

            if ($locked->current_discipline < 6) {
                throw $this->dictionary->invalid('discipline', 'eightd_verify_too_early');
            }

            $this->assertCorrectiveActionsDone($locked);

            EightDAction::query()->where('eight_d_id', $locked->id)->whereNotNull('capa_action_id')->where('status', 'done')->get()->each(function (EightDAction $action) use ($result, $data, $actorId): void {
                $capa = QmsCapaAction::query()->find($action->capa_action_id);

                if ($capa !== null && $capa->status === 'completed') {
                    $this->capa->verifyEffectiveness($capa, $result, $data['notes'] ?? null, $actorId);
                }
            });

            $changes = [
                'effectiveness_verified_at' => now(),
                'effectiveness_result' => $result,
                'effectiveness_notes' => $data['notes'] ?? null,
            ];

            if ($result === 'not_effective') {
                $changes += ['current_discipline' => min((int) $locked->current_discipline, 5), 'status' => 'in_progress'];
            } elseif ($locked->status === 'completed') {
                $changes['status'] = 'verified';
            }

            $locked->update($changes);
            $this->ledger->record('QMC_EIGHT_D_EFFECTIVENESS_CHECKED', $locked, ['result' => $result]);

            return $this->find((string) $locked->id);
        });
    }

    /**
     * Signs off and closes the report: every open non-conformity of the report is closed through the quality module (which refuses with 422 while one of
     * its CAPA actions is unsettled; nothing is changed then).
     *
     * @param  array<string, mixed>  $data
     */
    public function close(EightDReport $report, array $data, ?string $actorId, bool $canApprove): EightDReport
    {
        if (! $canApprove) {
            throw new AuthorizationException;
        }

        return DB::transaction(function () use ($report, $data, $actorId): EightDReport {
            $locked = $this->lock($report);
            $this->assertActive($locked);

            if ($locked->current_discipline < 8) {
                throw $this->dictionary->invalid('discipline', 'eightd_close_needs_d8');
            }

            foreach (range(1, 7) as $discipline) {
                $this->assertDisciplineComplete($locked, $discipline);
            }

            $pending = EightDAction::query()->where('eight_d_id', $locked->id)->whereIn('status', ['open', 'in_progress'])->count();

            if ($pending > 0) {
                throw $this->dictionary->invalid('actions', 'eightd_actions_open', ['count' => $pending]);
            }

            foreach ($this->linkedNcrs($locked) as $ncr) {
                if ($ncr->isOpen()) {
                    $this->nonconformities->close($ncr, $data['closure_notes'] ?? $locked->number, $actorId);
                    NcrDetail::query()->where('ncr_id', $ncr->id)->update(['extended_status' => 'closed']);
                }
            }

            $locked->update([
                'status' => $locked->effectiveness_result === 'effective' ? 'verified' : 'completed',
                'closed_at' => now(),
                'd8_closure' => [
                    ...($locked->d8_closure ?? []),
                    'recognition_notes' => $data['recognition_notes'] ?? ($locked->d8_closure['recognition_notes'] ?? null),
                    'signed_off_by' => $this->uuidOrNull($actorId),
                    'signed_off_at' => now()->toIso8601String(),
                ],
            ]);
            $this->ledger->record('QMC_EIGHT_D_CLOSED', $locked, ['status' => $locked->status]);

            return $this->find((string) $locked->id);
        });
    }

    public function cancel(EightDReport $report, ?string $reason): EightDReport
    {
        return DB::transaction(function () use ($report, $reason): EightDReport {
            $locked = $this->lock($report);
            $this->assertActive($locked);

            EightDAction::query()->where('eight_d_id', $locked->id)->whereIn('status', ['open', 'in_progress'])->get()->each(function (EightDAction $action): void {
                $capa = $action->capa_action_id !== null ? QmsCapaAction::query()->find($action->capa_action_id) : null;

                if ($capa !== null && ! in_array($capa->status, QmsCapaAction::SettledStatuses, true)) {
                    $this->capa->cancel($capa);
                }

                $action->update(['status' => 'cancelled']);
            });

            $locked->update(['status' => 'cancelled', 'cancelled_at' => now(), 'cancel_reason' => $reason]);
            $this->ledger->record('QMC_EIGHT_D_CANCELLED', $locked);

            return $this->find((string) $locked->id);
        });
    }

    /**
     * Counts of the overdue work of the 8D reports: reports past their target date and open actions past theirs.
     *
     * @return array{reports: int, actions: int}
     */
    public function overdueCounts(): array
    {
        $today = now()->toDateString();

        return [
            'reports' => EightDReport::query()->whereIn('status', EightDReport::ActiveStatuses)->whereDate('target_date', '<', $today)->count(),
            'actions' => EightDAction::query()->whereIn('status', ['open', 'in_progress'])->whereDate('target_date', '<', $today)
                ->whereIn('eight_d_id', EightDReport::query()->select('id')->whereIn('status', EightDReport::ActiveStatuses))->count(),
        ];
    }

    public function isOverdue(EightDReport $report): bool
    {
        return in_array($report->status, EightDReport::ActiveStatuses, true) && $report->target_date !== null && $report->target_date->endOfDay()->isPast();
    }

    /**
     * @return Collection<int, QmsNonconformity>
     */
    public function linkedNcrs(EightDReport $report): Collection
    {
        return QmsNonconformity::query()->whereIn('id', EightDNcrLink::query()->select('ncr_id')->where('eight_d_id', $report->id))->orderBy('number')->get();
    }

    private function hydrate(EightDReport $report): EightDReport
    {
        $report->load('actions');

        return $this->attachNcrs($report);
    }

    private function attachNcrs(EightDReport $report): EightDReport
    {
        return $report->setRelation('ncrs', $this->linkedNcrs($report));
    }

    private function lock(EightDReport $report): EightDReport
    {
        return EightDReport::query()->whereKey($report->id)->lockForUpdate()->firstOrFail();
    }

    private function lockAction(EightDReport $report, EightDAction $action): EightDAction
    {
        return EightDAction::query()->where('eight_d_id', $report->id)->whereKey($action->id)->lockForUpdate()->firstOrFail();
    }

    private function assertActive(EightDReport $report): void
    {
        if (! in_array($report->status, EightDReport::ActiveStatuses, true)) {
            throw $this->dictionary->invalid('status', 'eightd_not_active', ['status' => $report->status]);
        }
    }

    /**
     * @param  list<string>  $ids
     * @return Collection<int, QmsNonconformity>
     */
    private function resolveNcrs(array $ids): Collection
    {
        if ($ids === []) {
            return new Collection;
        }

        $ncrs = QmsNonconformity::query()->whereIn('id', $ids)->get();

        if ($ncrs->count() !== count($ids)) {
            throw $this->dictionary->invalid('ncr_ids', 'eightd_ncr_not_found');
        }

        return $ncrs->values();
    }

    /**
     * @param  Collection<int, QmsNonconformity>  $ncrs
     */
    private function linkNcrs(EightDReport $report, Collection $ncrs): void
    {
        $linked = EightDNcrLink::query()->where('eight_d_id', $report->id)->pluck('ncr_id')->all();

        foreach ($ncrs as $ncr) {
            if (! in_array($ncr->id, $linked, true)) {
                EightDNcrLink::create(['tenant_id' => $this->tenantId(), 'eight_d_id' => $report->id, 'ncr_id' => $ncr->id]);
            }
        }
    }

    private function raiseCapa(EightDReport $report, EightDAction $action, ?string $actorId): QmsCapaAction
    {
        $owner = $action->assignee_id ?? $report->leader_id ?? $this->uuidOrNull($actorId);

        if ($owner === null) {
            throw $this->dictionary->invalid('assignee_id', 'eightd_action_needs_owner');
        }

        $ncr = $this->linkedNcrs($report)->first(static fn (QmsNonconformity $candidate): bool => $candidate->isOpen());

        return $this->capa->create($this->tenantId(), array_filter([
            'nonconformity_id' => $ncr?->id,
            'type' => $action->type,
            'title' => $action->title,
            'description' => $action->description,
            'owner_id' => $owner,
            'due_date' => ($action->target_date ?? $report->target_date ?? now()->addDays(30))->toDateString(),
        ], static fn (mixed $value): bool => $value !== null));
    }

    private function assertCorrectiveActionsDone(EightDReport $report): void
    {
        if ($this->correctiveActionsIncomplete($report)) {
            throw $this->dictionary->invalid('actions', 'eightd_d6_incomplete');
        }
    }

    private function assertDisciplineComplete(EightDReport $report, int $discipline): void
    {
        $actions = static fn (string $type, ?int $forDiscipline = null) => EightDAction::query()
            ->where('eight_d_id', $report->id)->where('type', $type)->where('status', '!=', 'cancelled')
            ->when($forDiscipline !== null, static fn ($query) => $query->where('discipline', $forDiscipline));

        $complete = match ($discipline) {
            1 => filled($report->leader_id) && filled($report->d1_team['leader_id'] ?? null),
            2 => filled($report->d2_problem['what'] ?? null) && ($report->d2_problem['how_many'] ?? null) !== null && ($report->d2_problem['how_many'] ?? '') !== '',
            3 => count($report->d3_containment['actions'] ?? []) + $actions('containment', 3)->count() > 0,
            4 => $report->d4_root_cause !== null && count($report->d4_root_cause['why_chain'] ?? []) >= 1 && filled($report->d4_root_cause['escape_point'] ?? null),
            5 => $actions('corrective', 5)->count() > 0,
            6 => ! $this->correctiveActionsIncomplete($report),
            7 => count($report->d7_prevention['items'] ?? []) > 0,
            default => true,
        };

        if (! $complete) {
            throw $this->dictionary->invalid('discipline', 'eightd_d'.$discipline.'_incomplete', ['discipline' => $discipline]);
        }
    }

    private function correctiveActionsIncomplete(EightDReport $report): bool
    {
        $corrective = EightDAction::query()->where('eight_d_id', $report->id)->where('type', 'corrective')->where('status', '!=', 'cancelled')->get();

        return $corrective->isEmpty() || $corrective->contains(static fn (EightDAction $action): bool => $action->status !== 'done' || (blank($action->evidence_notes) && $action->evidence_document_id === null));
    }
}
