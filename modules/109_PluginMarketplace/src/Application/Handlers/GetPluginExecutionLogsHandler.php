<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Handlers;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\PluginMarketplace\Application\Queries\GetPluginExecutionLogsQuery;
use Modules\PluginMarketplace\Domain\Repositories\PluginExecutionAuditRepository;
use Modules\PluginMarketplace\Models\PluginExecutionAudit;

/**
 * GetPluginExecutionLogsQuery: paginated execution audit of the active company.
 */
final class GetPluginExecutionLogsHandler
{
    public function __construct(private readonly PluginExecutionAuditRepository $audit) {}

    /**
     * @return LengthAwarePaginator<int, PluginExecutionAudit>
     */
    public function handle(GetPluginExecutionLogsQuery $query): LengthAwarePaginator
    {
        return $this->audit->paginate(
            ['plugin_id' => $query->pluginId, 'success' => $query->success, 'from' => $query->from, 'to' => $query->to],
            $query->perPage,
            $query->page,
        );
    }
}
