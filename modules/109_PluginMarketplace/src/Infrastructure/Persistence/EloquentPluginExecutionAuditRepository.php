<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Infrastructure\Persistence;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\PluginMarketplace\Domain\Repositories\PluginExecutionAuditRepository;
use Modules\PluginMarketplace\Models\PluginExecutionAudit;

final class EloquentPluginExecutionAuditRepository implements PluginExecutionAuditRepository
{
    private const int ERROR_LIMIT = 4000;

    public function record(string $tenantId, string $pluginId, string $hook, ?string $extensionPoint, int $durationMs, bool $success, ?string $error): PluginExecutionAudit
    {
        return PluginExecutionAudit::withoutGlobalScopes()->create([
            'tenant_id' => $tenantId,
            'plugin_id' => $pluginId,
            'hook_event_name' => $hook,
            'extension_point' => $extensionPoint,
            'duration_ms' => $durationMs,
            'success' => $success,
            'error_log' => $error === null ? null : mb_substr($error, 0, self::ERROR_LIMIT),
            'executed_at' => now(),
        ]);
    }

    public function paginate(array $filters, int $perPage, int $page): LengthAwarePaginator
    {
        $query = PluginExecutionAudit::query()->orderByDesc('executed_at');

        if (filled($filters['plugin_id'] ?? null)) {
            $query->where('plugin_id', $filters['plugin_id']);
        }

        if (isset($filters['success'])) {
            $query->where('success', (bool) $filters['success']);
        }

        if (filled($filters['from'] ?? null)) {
            $query->where('executed_at', '>=', $filters['from']);
        }

        if (filled($filters['to'] ?? null)) {
            $query->where('executed_at', '<=', $filters['to']);
        }

        return $query->paginate($perPage, ['*'], 'page', $page);
    }
}
