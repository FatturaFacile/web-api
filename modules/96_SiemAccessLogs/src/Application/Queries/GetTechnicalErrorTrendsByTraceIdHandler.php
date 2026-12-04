<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Queries;

use Illuminate\Pagination\LengthAwarePaginator;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\SiemAccessLogs\Domain\Enums\ServiceComponent;
use Modules\SiemAccessLogs\Models\SystemTechnicalErrorLog;

final class GetTechnicalErrorTrendsByTraceIdHandler
{
    private const SERIES_LIMIT = 20000;

    /**
     * @return array{
     *     errors: LengthAwarePaginator<int, SystemTechnicalErrorLog>,
     *     timeline: list<SystemTechnicalErrorLog>,
     *     series: list<array{bucket: string, http_4xx: int, http_5xx: int, slow_queries: int, failed_jobs: int}>
     * }
     */
    public function handle(GetTechnicalErrorTrendsByTraceIdQuery $query): array
    {
        $from = $query->from ?? now()->subDay();
        // A bound without microseconds sorts before a record of the same second: leave a margin on the open end.
        $to = $query->to ?? now()->addMinute();

        $errors = SystemTechnicalErrorLog::query()
            ->forTenant($query->tenantId)
            ->when($query->traceId !== null, fn ($q) => $q->where('trace_id', strtolower((string) $query->traceId)))
            ->when($query->component !== null, fn ($q) => $q->where('service_component', $query->component?->value))
            ->when($query->severity !== null, fn ($q) => $q->where('severity', $query->severity?->value))
            ->where('occurred_at', '>=', $from)->where('occurred_at', '<=', $to)
            ->orderByDesc('occurred_at')
            ->paginate($query->perPage, ['*'], 'page', $query->page);

        $timeline = $query->traceId === null ? [] : SystemTechnicalErrorLog::query()
            ->forTenant($query->tenantId)
            ->where('trace_id', strtolower($query->traceId))
            ->orderBy('occurred_at')
            ->limit(500)
            ->get()
            ->all();

        return ['errors' => $errors, 'timeline' => $timeline, 'series' => $this->series($query, Carbon::instance($from), Carbon::instance($to))];
    }

    /**
     * @return list<array{bucket: string, http_4xx: int, http_5xx: int, slow_queries: int, failed_jobs: int}>
     */
    private function series(GetTechnicalErrorTrendsByTraceIdQuery $query, Carbon $from, Carbon $to): array
    {
        $format = $query->bucket === 'day' ? 'Y-m-d' : 'Y-m-d H:00';
        /** @var array<string, array{bucket: string, http_4xx: int, http_5xx: int, slow_queries: int, failed_jobs: int}> $buckets */
        $buckets = [];
        // By reference: an arrow function copies the array when it is created and would never see the buckets filled afterwards.
        $slot = function (string $key) use (&$buckets): array {
            return $buckets[$key] ?? ['bucket' => $key, 'http_4xx' => 0, 'http_5xx' => 0, 'slow_queries' => 0, 'failed_jobs' => 0];
        };

        $rows = SystemTechnicalErrorLog::query()->forTenant($query->tenantId)
            ->where('occurred_at', '>=', $from)->where('occurred_at', '<=', $to)
            ->orderBy('occurred_at')->limit(self::SERIES_LIMIT)
            ->get(['occurred_at', 'http_status_code', 'service_component']);

        foreach ($rows as $row) {
            $key = $row->occurred_at->clone()->utc()->format($format);
            $entry = $slot($key);
            $status = (int) $row->http_status_code;

            if ($status >= 500) {
                $entry['http_5xx']++;
            } elseif ($status >= 400) {
                $entry['http_4xx']++;
            }

            if ($row->service_component === ServiceComponent::QueueWorker) {
                $entry['failed_jobs']++;
            }

            $buckets[$key] = $entry;
        }

        if (Schema::hasTable('observability_slow_queries')) {
            $captured = DB::table('observability_slow_queries')->where('tenant_id', $query->tenantId)->where('kind', 'slow')
                ->where('captured_at', '>=', $from)->where('captured_at', '<=', $to)->limit(self::SERIES_LIMIT)->pluck('captured_at');

            foreach ($captured as $moment) {
                $key = Carbon::parse((string) $moment, 'UTC')->format($format);
                $entry = $slot($key);
                $entry['slow_queries']++;
                $buckets[$key] = $entry;
            }
        }

        ksort($buckets);

        return array_values($buckets);
    }
}
