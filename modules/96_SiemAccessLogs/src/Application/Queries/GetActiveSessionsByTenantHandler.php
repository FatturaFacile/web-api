<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Queries;

use Illuminate\Pagination\LengthAwarePaginator;
use Modules\SiemAccessLogs\Models\ActiveUserSession;

final class GetActiveSessionsByTenantHandler
{
    /**
     * @return LengthAwarePaginator<int, ActiveUserSession>
     */
    public function handle(GetActiveSessionsByTenantQuery $query): LengthAwarePaginator
    {
        return ActiveUserSession::query()
            ->forTenant($query->tenantId)
            ->when($query->userId !== null, fn ($q) => $q->where('user_id', $query->userId))
            ->when($query->platform !== null, fn ($q) => $q->where('client_platform', $query->platform?->value))
            ->when($query->ipAddress !== null, fn ($q) => $q->where('ip_address', $query->ipAddress))
            ->when($query->status === 'active', fn ($q) => $q->live())
            ->when($query->status === 'revoked', fn ($q) => $q->whereNotNull('revoked_at'))
            ->orderByDesc('last_activity_at')
            ->paginate($query->perPage, ['*'], 'page', $query->page);
    }
}
