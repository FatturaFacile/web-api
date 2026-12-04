<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\GrantsInnovation\Domain\Enums\ProjectStatus;
use Modules\GrantsInnovation\Domain\Enums\ProjectType;
use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;
use Modules\GrantsInnovation\Models\InnovationProject;
use Modules\GrantsInnovation\Models\Milestone;
use Modules\GrantsInnovation\Models\PartnerPayment;

/**
 * Subsidised projects, the Innolink milestones and the cash payments to the academic partners.
 */
final class ProjectService
{
    private const array FIELDS = [
        'company_id', 'code', 'title', 'project_type', 'cup_code', 'granting_authority', 'external_portal_ref', 'statutory_clause_template', 'start_date', 'end_date', 'currency',
        'total_approved_budget', 'approved_grant_amount', 'cash_contribution_budget', 'in_kind_contribution_budget', 'double_dipping_strict_lock', 'status', 'project_manager_user_id',
    ];

    public function __construct(private readonly ReferenceData $reference) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, InnovationProject>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = InnovationProject::query()->orderByDesc('created_at');

        foreach (['project_type', 'status', 'granting_authority'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, (string) $filters[$column]);
            }
        }

        if (! empty($filters['search'])) {
            $needle = '%'.mb_strtolower((string) $filters['search']).'%';
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(title) LIKE ?', [$needle])->orWhereRaw('LOWER(code) LIKE ?', [$needle])->orWhereRaw('LOWER(cup_code) LIKE ?', [$needle]));
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws GrantsDomainException project_not_found
     */
    public function find(string $id): InnovationProject
    {
        return InnovationProject::query()->find($id) ?? throw GrantsDomainException::because('project_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): InnovationProject
    {
        $type = ProjectType::from((string) $data['project_type']);
        $data = $this->normalise($type, $data);

        if (InnovationProject::query()->where('code', $data['code'])->exists()) {
            throw GrantsDomainException::because('project_code_taken', ['code' => (string) $data['code']]);
        }

        return InnovationProject::query()->create(Arr::only($data, self::FIELDS) + ['status' => ProjectStatus::Draft->value, 'created_by' => $userId])->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): InnovationProject
    {
        $project = $this->find($id);
        $type = ProjectType::from((string) ($data['project_type'] ?? $project->project_type->value));
        $merged = $this->normalise($type, $data + ['cup_code' => $project->cup_code, 'statutory_clause_template' => $project->statutory_clause_template]);

        if (isset($data['code']) && InnovationProject::query()->where('code', $data['code'])->whereKeyNot($project->id)->exists()) {
            throw GrantsDomainException::because('project_code_taken', ['code' => (string) $data['code']]);
        }

        $project->update(Arr::only($merged, array_merge(array_keys($data), ['cup_code', 'statutory_clause_template'])));

        return $project->refresh();
    }

    public function delete(string $id): void
    {
        $project = $this->find($id);

        if ($project->status === ProjectStatus::Closed) {
            throw GrantsDomainException::because('project_closed');
        }

        $project->delete();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function normalise(ProjectType $type, array $data): array
    {
        $cup = isset($data['cup_code']) ? strtoupper(trim((string) $data['cup_code'])) : null;

        if ($type->requiresCup() && ($cup === null || $cup === '')) {
            throw GrantsDomainException::because('cup_required', ['type' => $type->value]);
        }

        $data['cup_code'] = $cup === '' ? null : $cup;

        if (empty($data['statutory_clause_template'])) {
            $data['statutory_clause_template'] = $this->reference->clauseTemplate($type);
        }

        $data['currency'] = $data['currency'] ?? ($type->isSwiss() ? 'CHF' : 'EUR');

        return $data;
    }

    /**
     * @return array{cash_budget: float, cash_paid: float, cash_balance: float, in_kind_budget: float, in_kind_booked: float, in_kind_balance: float}
     */
    public function contributionBalance(InnovationProject $project): array
    {
        $paid = (float) PartnerPayment::query()->where('project_id', $project->id)->sum('amount');
        $inKind = (float) DB::table('grants_rd_innosuisse_timesheets')->where('project_id', $project->id)->whereNull('deleted_at')
            ->where('contribution_type', '!=', 'RD_IT')->sum('total_eligible_cost');

        return [
            'cash_budget' => (float) $project->cash_contribution_budget,
            'cash_paid' => round($paid, 2),
            'cash_balance' => round((float) $project->cash_contribution_budget - $paid, 2),
            'in_kind_budget' => (float) $project->in_kind_contribution_budget,
            'in_kind_booked' => round($inKind, 2),
            'in_kind_balance' => round((float) $project->in_kind_contribution_budget - $inKind, 2),
        ];
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function saveMilestone(string $projectId, array $data, ?string $milestoneId = null): Milestone
    {
        $project = $this->find($projectId);
        $payload = Arr::only($data, ['code', 'title', 'due_date', 'cash_budget', 'in_kind_budget', 'status']);

        if ($milestoneId !== null) {
            $milestone = Milestone::query()->where('project_id', $project->id)->find($milestoneId) ?? throw GrantsDomainException::because('milestone_not_found', [], 404);
            $milestone->update($payload);

            return $milestone->refresh();
        }

        if (Milestone::query()->where('project_id', $project->id)->where('code', $payload['code'])->exists()) {
            throw GrantsDomainException::because('milestone_code_taken', ['code' => (string) $payload['code']]);
        }

        return Milestone::query()->create($payload + ['project_id' => $project->id]);
    }

    /**
     * Milestones with the cash paid to the partners and the in-kind cost booked up to the due date of each.
     *
     * @return list<array<string, mixed>>
     */
    public function milestones(string $projectId): array
    {
        $project = $this->find($projectId);
        $payments = PartnerPayment::query()->where('project_id', $project->id)->get();

        return Milestone::query()->where('project_id', $project->id)->orderBy('due_date')->get()->map(static fn (Milestone $milestone): array => [
            'id' => (string) $milestone->id, 'code' => $milestone->code, 'title' => $milestone->title, 'due_date' => $milestone->due_date?->toDateString(), 'status' => $milestone->status,
            'cash_budget' => (float) $milestone->cash_budget, 'in_kind_budget' => (float) $milestone->in_kind_budget,
            'cash_paid' => round((float) $payments->where('milestone_id', $milestone->id)->sum('amount'), 2),
        ])->all();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function addPartnerPayment(string $projectId, array $data, ?string $userId): PartnerPayment
    {
        $project = $this->find($projectId);

        if (! $project->project_type->isSwiss()) {
            throw GrantsDomainException::because('partner_payments_swiss_only');
        }

        return PartnerPayment::query()->create(Arr::only($data, ['milestone_id', 'partner_code', 'invoice_ref', 'amount', 'paid_at']) + ['project_id' => $project->id, 'created_by' => $userId]);
    }

    /**
     * @return Collection<int, PartnerPayment>
     */
    public function partnerPayments(string $projectId): Collection
    {
        return PartnerPayment::query()->where('project_id', $this->find($projectId)->id)->orderByDesc('paid_at')->get();
    }
}
