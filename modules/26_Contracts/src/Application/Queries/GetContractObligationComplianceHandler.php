<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Queries;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\Contracts\Domain\Enums\ObligationStatus;
use Modules\Contracts\Models\ClmContractObligation;

final class GetContractObligationComplianceHandler
{
    /**
     * @return array{
     *   summary: array{total: int, pending: int, in_progress: int, completed: int, overdue: int, waived: int, compliance_rate_pct: float},
     *   obligations: LengthAwarePaginator<int, ClmContractObligation>
     * }
     */
    public function handle(GetContractObligationComplianceQuery $query): array
    {
        $today = CarbonImmutable::today();

        $base = ClmContractObligation::query()
            ->when($query->contractId, static fn (Builder $q, string $id): Builder => $q->where('contract_id', $id))
            ->when($query->ownerUserId, static fn (Builder $q, string $uid): Builder => $q->where('owner_user_id', $uid));

        $total = (clone $base)->count();
        $completed = (clone $base)->where('status', ObligationStatus::Completed->value)->count();
        $waived = (clone $base)->where('status', ObligationStatus::Waived->value)->count();
        $overdue = (clone $base)->where('status', ObligationStatus::Overdue->value)->count();
        $inProgress = (clone $base)->where('status', ObligationStatus::InProgress->value)->count();
        $pending = (clone $base)->where('status', ObligationStatus::Pending->value)->count();

        $denominator = max(1, $total - $waived);
        $compliancePct = $total === 0 ? 100.0 : round(($completed / $denominator) * 100.0, 2);

        $list = (clone $base)
            ->with(['contract', 'owner', 'completedBy'])
            ->when($query->status, static fn (Builder $q, string $s): Builder => $q->where('status', $s))
            ->when($query->obligationType, static fn (Builder $q, string $t): Builder => $q->where('obligation_type', $t))
            ->when($query->dueWithinDays !== null, static fn (Builder $q): Builder => $q
                ->whereIn('status', [ObligationStatus::Pending->value, ObligationStatus::InProgress->value])
                ->whereDate('due_date', '>=', $today->toDateString())
                ->whereDate('due_date', '<=', $today->addDays((int) $query->dueWithinDays)->toDateString()))
            ->orderBy('due_date')
            ->paginate(min(100, max(5, $query->perPage)));

        return [
            'summary' => [
                'total' => $total,
                'pending' => $pending,
                'in_progress' => $inProgress,
                'completed' => $completed,
                'overdue' => $overdue,
                'waived' => $waived,
                'compliance_rate_pct' => $compliancePct,
            ],
            'obligations' => $list,
        ];
    }
}
