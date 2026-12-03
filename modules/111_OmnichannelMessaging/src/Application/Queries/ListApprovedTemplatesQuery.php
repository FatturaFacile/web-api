<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Queries;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Pagination\LengthAwarePaginator;
use Modules\OmnichannelMessaging\Domain\Enums\ApprovalStatus;
use Modules\OmnichannelMessaging\Models\ApprovedMessageTemplate;

/**
 * The message templates of the company, filtered by account, language, category and approval state.
 */
final class ListApprovedTemplatesQuery
{
    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, ApprovedMessageTemplate>
     */
    public function handle(array $filters, int $perPage = 100): LengthAwarePaginator
    {
        return $this->query($filters)->paginate(max(1, min(200, $perPage)));
    }

    /**
     * Templates a user can send right now: approved and active.
     *
     * @return list<ApprovedMessageTemplate>
     */
    public function usable(): array
    {
        return $this->query(['approval_status' => ApprovalStatus::Approved->value, 'is_active' => true])
            ->whereHas('account', fn ($account) => $account->where('is_active', true))
            ->get()
            ->all();
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Builder<ApprovedMessageTemplate>
     */
    private function query(array $filters): Builder
    {
        $query = ApprovedMessageTemplate::query()->with('account');

        foreach (['account_id', 'locale_code', 'category', 'approval_status'] as $column) {
            if (is_string($filters[$column] ?? null) && $filters[$column] !== '') {
                $query->where($column, $filters[$column]);
            }
        }

        if (isset($filters['is_active']) && $filters['is_active'] !== '') {
            $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN));
        }

        return $query->orderBy('template_code')->orderBy('locale_code');
    }
}
