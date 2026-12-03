<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\QualityInspection\Application\Commands\ManageCapa8DWorkflowCommand;
use Modules\QualityInspection\Domain\Enums\ActionKind;
use Modules\QualityInspection\Domain\Enums\ActionStatus;
use Modules\QualityInspection\Domain\Enums\EightDDiscipline;
use Modules\QualityInspection\Domain\Enums\EightDStatus;
use Modules\QualityInspection\Domain\Enums\FishboneCategory;
use Modules\QualityInspection\Domain\Enums\VerificationOutcome;
use Modules\QualityInspection\Domain\Exceptions\QualityInspectionException;
use Modules\QualityInspection\Models\QiEightD;
use Modules\QualityInspection\Models\QiEightDAction;
use Modules\QualityInspection\Models\QiNcr;

/**
 * The 8D / CAPA workflow. An investigation is opened for one or more NCRs and moves through the disciplines one at a time: D1 team and
 * lead, D2 problem description (5W2H), D3 containment tasks, D4 root cause (5 whys and Ishikawa 6M), D5 corrective tasks, D6 implementation
 * and validation, D7 preventive tasks and systemic updates, D8 effectiveness verification with sign-off. A discipline can only be left when
 * its content is there; a failed effectiveness verification sends the investigation back to D4.
 */
final readonly class EightDService
{
    public function __construct(private QiNumbers $numbers, private QiLedger $ledger) {}

    /**
     * @param  array<string, mixed>  $filters  status, discipline, ncr_id, lead_owner_id
     * @return LengthAwarePaginator<int, QiEightD>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return QiEightD::query()
            ->with(['ncrs', 'actions'])
            ->when(isset($filters['status']), static fn ($query) => $query->where('status', (string) $filters['status']))
            ->when(isset($filters['discipline']), static fn ($query) => $query->where('current_discipline', (string) $filters['discipline']))
            ->when(isset($filters['lead_owner_id']), static fn ($query) => $query->where('lead_owner_id', (string) $filters['lead_owner_id']))
            ->when(isset($filters['ncr_id']), static fn ($query) => $query->whereHas('ncrs', static fn ($inner) => $inner->where('qi_ncrs.id', (string) $filters['ncr_id'])))
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    public function find(string $id): QiEightD
    {
        return QiEightD::query()->with(['ncrs', 'actions'])->findOrFail($id);
    }

    public function handle(ManageCapa8DWorkflowCommand $command): QiEightD
    {
        return DB::transaction(fn (): QiEightD => match ($command->operation) {
            'create' => $this->create($command),
            'update' => $this->update($this->lock($command), $command->payload),
            'add_action' => $this->addAction($this->lock($command), $command->payload),
            'update_action' => $this->updateAction($this->lock($command), $command->payload),
            'remove_action' => $this->removeAction($this->lock($command), $command->payload),
            'link_ncr' => $this->linkNcr($this->lock($command), $command->payload),
            'advance' => $this->advance($this->lock($command), $command->actorId),
            'verify' => $this->verify($this->lock($command), $command->payload, $command->actorId),
            default => throw QualityInspectionException::because('operation_unknown'),
        });
    }

    private function create(ManageCapa8DWorkflowCommand $command): QiEightD
    {
        $payload = $command->payload;
        $ncrIds = array_values(array_unique((array) ($payload['ncr_ids'] ?? [])));

        if ($ncrIds === []) {
            throw QualityInspectionException::because('ncr_required');
        }

        $tenantId = $this->tenantId();
        $investigation = QiEightD::create([
            'tenant_id' => $tenantId,
            'number' => $this->numbers->next('qi_eight_d_investigations', QiNumbers::EightD, $tenantId),
            'title' => $payload['title'],
            'status' => EightDStatus::OPEN->value,
            'current_discipline' => EightDDiscipline::D1->value,
            'lead_owner_id' => $payload['lead_owner_id'] ?? null,
            'team_member_ids' => $payload['team_member_ids'] ?? [],
        ]);

        $this->syncNcrs($investigation, $ncrIds);
        $this->ledger->record('QI_8D_OPENED', $investigation, ['ncrs' => count($ncrIds)]);

        return $investigation->load(['ncrs', 'actions']);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function update(QiEightD $investigation, array $payload): QiEightD
    {
        $this->assertOpen($investigation);

        $attributes = array_intersect_key($payload, array_flip([
            'title', 'lead_owner_id', 'team_member_ids', 'problem_description', 'root_cause_summary', 'implementation_notes', 'validation_notes',
            'systemic_notes', 'effectiveness_check_date',
        ]));

        if (array_key_exists('five_whys', $payload)) {
            $attributes['five_whys'] = collect((array) $payload['five_whys'])
                ->map(static fn (array $row): array => ['why' => (string) ($row['why'] ?? ''), 'answer' => (string) ($row['answer'] ?? '')])
                ->filter(static fn (array $row): bool => trim($row['answer']) !== '' || trim($row['why']) !== '')
                ->values()->take(7)->all();
        }

        if (array_key_exists('ishikawa', $payload)) {
            $attributes['ishikawa'] = $this->normaliseIshikawa((array) $payload['ishikawa']);
        }

        $investigation->fill($attributes)->save();

        return $investigation->load(['ncrs', 'actions']);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function addAction(QiEightD $investigation, array $payload): QiEightD
    {
        $this->assertOpen($investigation);
        $kind = ActionKind::from((string) $payload['kind']);

        QiEightDAction::create([
            'eight_d_id' => $investigation->id,
            'tenant_id' => $investigation->tenant_id,
            'kind' => $kind->value,
            'description' => $payload['description'],
            'assignee_id' => $payload['assignee_id'] ?? null,
            'due_date' => $payload['due_date'] ?? null,
            'status' => ActionStatus::OPEN->value,
        ]);

        return $investigation->load(['ncrs', 'actions']);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function updateAction(QiEightD $investigation, array $payload): QiEightD
    {
        $this->assertOpen($investigation);
        $action = QiEightDAction::query()->where('eight_d_id', $investigation->id)->findOrFail((string) $payload['action_id']);
        $attributes = array_intersect_key($payload, array_flip(['description', 'assignee_id', 'due_date', 'status']));

        if (isset($attributes['status'])) {
            $status = ActionStatus::from((string) $attributes['status']);
            $attributes['completed_at'] = $status === ActionStatus::COMPLETED ? now() : null;
        }

        $action->update($attributes);

        return $investigation->load(['ncrs', 'actions']);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function removeAction(QiEightD $investigation, array $payload): QiEightD
    {
        $this->assertOpen($investigation);
        QiEightDAction::query()->where('eight_d_id', $investigation->id)->findOrFail((string) $payload['action_id'])->delete();

        return $investigation->load(['ncrs', 'actions']);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function linkNcr(QiEightD $investigation, array $payload): QiEightD
    {
        $this->assertOpen($investigation);
        $this->syncNcrs($investigation, [(string) $payload['ncr_id']], false);

        return $investigation->load(['ncrs', 'actions']);
    }

    private function advance(QiEightD $investigation, ?string $actorId): QiEightD
    {
        $this->assertOpen($investigation);
        $current = EightDDiscipline::from($investigation->current_discipline);
        $next = $this->nextDiscipline($current);

        if ($next === null) {
            throw QualityInspectionException::because('use_verify_for_d8');
        }

        $this->assertReadyToLeave($investigation, $current);

        $investigation->forceFill(['current_discipline' => $next->value, 'status' => EightDStatus::IN_PROGRESS->value])->save();
        $this->ledger->record('QI_8D_ADVANCED', $investigation, ['to' => $next->value, 'by' => $actorId]);

        return $investigation->load(['ncrs', 'actions']);
    }

    /**
     * D8: effective closes the investigation (sign-off), not effective sends it back to D4 for a new root cause analysis.
     *
     * @param  array<string, mixed>  $payload
     */
    private function verify(QiEightD $investigation, array $payload, ?string $actorId): QiEightD
    {
        $this->assertOpen($investigation);

        if ($investigation->current_discipline !== EightDDiscipline::D8->value) {
            throw QualityInspectionException::because('not_in_d8');
        }

        $this->assertReadyToLeave($investigation, EightDDiscipline::D7);
        $outcome = VerificationOutcome::from((string) $payload['outcome']);

        if ($outcome === VerificationOutcome::PENDING) {
            throw QualityInspectionException::because('verification_outcome_required');
        }

        if ($outcome === VerificationOutcome::EFFECTIVE) {
            $investigation->forceFill([
                'verification_outcome' => $outcome->value,
                'verification_notes' => $payload['notes'] ?? null,
                'signed_off_by' => $actorId,
                'signed_off_at' => now(),
                'status' => EightDStatus::CLOSED->value,
                'closed_at' => now(),
            ])->save();
        } else {
            $investigation->forceFill([
                'verification_outcome' => VerificationOutcome::PENDING->value,
                'verification_notes' => $payload['notes'] ?? null,
                'current_discipline' => EightDDiscipline::D4->value,
                'status' => EightDStatus::IN_PROGRESS->value,
            ])->save();
        }

        $this->ledger->record('QI_8D_VERIFIED', $investigation, ['outcome' => $outcome->value, 'by' => $actorId]);

        return $investigation->load(['ncrs', 'actions']);
    }

    private function assertReadyToLeave(QiEightD $investigation, EightDDiscipline $discipline): void
    {
        $actions = fn (ActionKind $kind) => QiEightDAction::query()->where('eight_d_id', $investigation->id)->where('kind', $kind->value)->where('status', '!=', ActionStatus::CANCELLED->value);

        $ready = match ($discipline) {
            EightDDiscipline::D1 => $investigation->lead_owner_id !== null,
            EightDDiscipline::D2 => ! empty($investigation->problem_description),
            EightDDiscipline::D3 => $actions(ActionKind::CONTAINMENT)->exists(),
            EightDDiscipline::D4 => ! empty($investigation->five_whys) || $this->ishikawaFilled($investigation->ishikawa),
            EightDDiscipline::D5 => $actions(ActionKind::CORRECTIVE)->exists(),
            EightDDiscipline::D6 => ! $actions(ActionKind::CORRECTIVE)->where('status', '!=', ActionStatus::COMPLETED->value)->exists() && trim((string) $investigation->validation_notes) !== '',
            EightDDiscipline::D7 => $actions(ActionKind::PREVENTIVE)->exists() && $investigation->effectiveness_check_date !== null,
            EightDDiscipline::D8 => true,
        };

        if (! $ready) {
            throw QualityInspectionException::because('discipline_incomplete', ['discipline' => $discipline->value]);
        }
    }

    private function nextDiscipline(EightDDiscipline $current): ?EightDDiscipline
    {
        $order = EightDDiscipline::cases();
        $index = array_search($current, $order, true);

        return $order[$index + 1] ?? null;
    }

    /**
     * @param  array<string, mixed>|null  $ishikawa
     */
    private function ishikawaFilled(?array $ishikawa): bool
    {
        foreach ((array) $ishikawa as $causes) {
            if (is_array($causes) && $causes !== []) {
                return true;
            }
        }

        return false;
    }

    /**
     * @param  array<string, mixed>  $input
     * @return array<string, list<string>>
     */
    private function normaliseIshikawa(array $input): array
    {
        $result = [];

        foreach (FishboneCategory::cases() as $category) {
            $causes = (array) ($input[$category->value] ?? []);
            $result[$category->value] = array_values(array_filter(array_map(static fn ($cause): string => trim((string) $cause), $causes), static fn (string $cause): bool => $cause !== ''));
        }

        return $result;
    }

    /**
     * @param  list<string>  $ncrIds
     */
    private function syncNcrs(QiEightD $investigation, array $ncrIds, bool $replace = true): void
    {
        $found = QiNcr::query()->whereIn('id', $ncrIds)->pluck('id')->all();

        if (count($found) !== count($ncrIds)) {
            throw QualityInspectionException::because('ncr_not_found', [], 404);
        }

        $replace ? $investigation->ncrs()->sync($found) : $investigation->ncrs()->syncWithoutDetaching($found);
    }

    private function lock(ManageCapa8DWorkflowCommand $command): QiEightD
    {
        /** @var QiEightD */
        return QiEightD::query()->whereKey((string) $command->eightDId)->lockForUpdate()->firstOrFail();
    }

    private function assertOpen(QiEightD $investigation): void
    {
        if (in_array($investigation->status, [EightDStatus::CLOSED->value, EightDStatus::CANCELLED->value], true)) {
            throw QualityInspectionException::because('eight_d_closed');
        }
    }

    private function tenantId(): ?string
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        return $tenantId === null ? null : (string) $tenantId;
    }
}
