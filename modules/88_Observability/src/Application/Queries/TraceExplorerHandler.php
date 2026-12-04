<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Queries;

use Illuminate\Support\Facades\DB;
use Modules\Observability\Explorer\LogExplorer;

/**
 * Read model of the trace and log explorer: the sampled requests (with their trace and correlation ids), the slow queries and N+1 captures of the
 * same traces, and the structured log lines that share the ids.
 */
final class TraceExplorerHandler
{
    public function __construct(private readonly LogExplorer $logs) {}

    /**
     * @return array{requests: list<array<string, mixed>>, queries: list<array<string, mixed>>, logs: list<array<string, mixed>>}
     */
    public function handle(TraceExplorerQuery $query): array
    {
        $requests = DB::table('observability_endpoint_samples')
            ->when($query->correlationId, fn ($q, string $id) => $q->where('correlation_id', $id))
            ->when($query->traceId, fn ($q, string $id) => $q->where('trace_id', $id))
            ->when($query->tenantId, fn ($q, string $id) => $q->where('tenant_id', $id))
            ->when($query->route, fn ($q, string $route) => $q->where('route', 'like', '%'.str_replace(['%', '_'], ['\\%', '\\_'], $route).'%'))
            ->when($query->status, fn ($q, string $status) => $this->applyStatus($q, $status))
            ->when($query->from, fn ($q, $from) => $q->where('captured_at', '>=', $from->format('Y-m-d H:i:s')))
            ->when($query->to, fn ($q, $to) => $q->where('captured_at', '<=', $to->format('Y-m-d H:i:s')))
            ->orderByDesc('captured_at')
            ->limit($query->limit)
            ->get();

        $traceIds = $requests->pluck('trace_id')->filter()->unique()->values()->all();

        if ($query->traceId !== null) {
            $traceIds[] = $query->traceId;
        }

        $slowQueries = $traceIds === []
            ? []
            : DB::table('observability_slow_queries')->whereIn('trace_id', array_unique($traceIds))->orderByDesc('captured_at')->limit(50)->get(['id', 'tenant_id', 'kind', 'sql_text', 'duration_ms', 'execution_count', 'trace_id', 'origin', 'captured_at'])->all();

        $logs = ($query->correlationId !== null || $query->traceId !== null || $query->tenantId !== null)
            ? $this->logs->search([
                'correlation_id' => $query->correlationId,
                'trace_id' => $query->traceId,
                'tenant_id' => $query->tenantId,
                'from' => $query->from,
                'to' => $query->to,
            ], 100)
            : [];

        return [
            'requests' => $requests->map(static fn (object $row): array => [
                'id' => (string) $row->id,
                'tenant_id' => $row->tenant_id,
                'method' => (string) $row->method,
                'route' => (string) $row->route,
                'status_code' => (int) $row->status_code,
                'duration_ms' => (float) $row->duration_ms,
                'db_query_count' => (int) $row->db_query_count,
                'db_time_ms' => (float) $row->db_time_ms,
                'trace_id' => $row->trace_id,
                'correlation_id' => $row->correlation_id,
                'captured_at' => (string) $row->captured_at,
            ])->all(),
            'queries' => array_map(static fn (object $row): array => [
                'id' => (string) $row->id,
                'tenant_id' => $row->tenant_id,
                'kind' => (string) $row->kind,
                'sql' => (string) $row->sql_text,
                'duration_ms' => (float) $row->duration_ms,
                'execution_count' => (int) $row->execution_count,
                'trace_id' => $row->trace_id,
                'origin' => $row->origin,
                'captured_at' => (string) $row->captured_at,
            ], $slowQueries),
            'logs' => $logs,
        ];
    }

    private function applyStatus(mixed $query, string $status): mixed
    {
        if (preg_match('/^[2-5]xx$/', $status) === 1) {
            $class = (int) $status[0];

            return $query->whereBetween('status_code', [$class * 100, $class * 100 + 99]);
        }

        return ctype_digit($status) ? $query->where('status_code', (int) $status) : $query;
    }
}
