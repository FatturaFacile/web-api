<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Repositories;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\PluginMarketplace\Models\PluginExecutionAudit;

/**
 * The execution audit of the sandbox.
 */
interface PluginExecutionAuditRepository
{
    public function record(string $tenantId, string $pluginId, string $hook, ?string $extensionPoint, int $durationMs, bool $success, ?string $error): PluginExecutionAudit;

    /**
     * @param  array{plugin_id?: string|null, success?: bool|null, from?: string|null, to?: string|null}  $filters
     * @return LengthAwarePaginator<int, PluginExecutionAudit>
     */
    public function paginate(array $filters, int $perPage, int $page): LengthAwarePaginator;
}
