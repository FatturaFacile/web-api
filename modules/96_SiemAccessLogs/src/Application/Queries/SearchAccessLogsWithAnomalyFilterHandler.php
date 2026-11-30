<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Queries;

use Illuminate\Pagination\LengthAwarePaginator;
use Modules\SiemAccessLogs\Models\UserAccessLog;

final class SearchAccessLogsWithAnomalyFilterHandler
{
    /**
     * @return LengthAwarePaginator<int, UserAccessLog>
     */
    public function handle(SearchAccessLogsWithAnomalyFilterQuery $query): LengthAwarePaginator
    {
        return UserAccessLog::query()
            ->forTenant($query->tenantId)
            ->when($query->from !== null, fn ($q) => $q->where('occurred_at', '>=', $query->from))
            ->when($query->to !== null, fn ($q) => $q->where('occurred_at', '<=', $query->to))
            ->when($query->eventType !== null, fn ($q) => $q->where('event_type', $query->eventType?->value))
            ->when($query->userId !== null, fn ($q) => $q->where('user_id', $query->userId))
            ->when($query->ipAddress !== null, fn ($q) => $q->where('ip_address', $query->ipAddress))
            ->when($query->countryCode !== null, fn ($q) => $q->where('geo_country_code', strtoupper((string) $query->countryCode)))
            ->when($query->platform !== null, fn ($q) => $q->where('client_platform', $query->platform?->value))
            ->when($query->sysadminOnly, fn ($q) => $q->where('is_sysadmin_action', true))
            ->when($query->anomaly !== null, fn ($q) => $q->where('anomaly', $query->anomaly?->value))
            ->when($query->anomaly === null && $query->anyAnomaly, fn ($q) => $q->whereNotNull('anomaly'))
            ->orderByDesc('occurred_at')
            ->orderByDesc('chain_sequence')
            ->paginate($query->perPage, ['*'], 'page', $query->page);
    }
}
