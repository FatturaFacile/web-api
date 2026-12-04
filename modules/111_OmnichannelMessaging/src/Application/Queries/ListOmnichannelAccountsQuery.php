<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Queries;

use Illuminate\Pagination\LengthAwarePaginator;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * The channel accounts of the company, optionally narrowed to one channel type or to the active ones.
 */
final class ListOmnichannelAccountsQuery
{
    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, OmnichannelMessagingAccount>
     */
    public function handle(array $filters, int $perPage = 50): LengthAwarePaginator
    {
        $query = OmnichannelMessagingAccount::query();

        if (is_string($filters['channel_type'] ?? null) && $filters['channel_type'] !== '') {
            $query->where('channel_type', $filters['channel_type']);
        }

        if (isset($filters['is_active']) && $filters['is_active'] !== '') {
            $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN));
        }

        return $query->orderBy('display_name')->paginate(max(1, min(100, $perPage)));
    }
}
