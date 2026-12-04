<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Queries;

use Illuminate\Pagination\LengthAwarePaginator;
use Modules\SandboxProvisioning\Domain\Enums\SinkholeChannel;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use Modules\SandboxProvisioning\Models\SandboxOutboundSinkholeLog;

/**
 * Pages of what the sink-hole intercepted in an environment, newest first, optionally of one channel.
 */
final class ListSinkholeLogsQuery
{
    /**
     * @return LengthAwarePaginator<int, SandboxOutboundSinkholeLog>
     */
    public function handle(SandboxEnvironment $environment, ?string $channel = null, int $perPage = 25): LengthAwarePaginator
    {
        $query = SandboxOutboundSinkholeLog::query()->whereIn('tenant_id', $environment->tenantIds());

        if ($channel !== null && SinkholeChannel::tryFrom($channel) !== null) {
            $query->where('channel', $channel);
        }

        return $query->orderByDesc('occurred_at')->orderByDesc('id')->paginate(max(1, min(100, $perPage)));
    }
}
