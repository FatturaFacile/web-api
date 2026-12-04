<?php

declare(strict_types=1);

namespace Modules\Observability\Explorer;

use Illuminate\Support\Carbon;
use Throwable;

/**
 * Searches the structured JSON log (one object per line, written by the observability_file channel) by correlation id, trace id, tenant and level.
 * Only the tail of the newest files is scanned, so a search never reads a whole multi-gigabyte log.
 */
final class LogExplorer
{
    /**
     * @param  array{correlation_id?: string|null, trace_id?: string|null, tenant_id?: string|null, level?: string|null, from?: Carbon|null, to?: Carbon|null, text?: string|null}  $filters
     * @return list<array<string, mixed>> newest first
     */
    public function search(array $filters, int $limit = 100): array
    {
        $results = [];

        foreach ($this->files() as $file) {
            foreach (array_reverse($this->tail($file)) as $line) {
                $entry = $this->parse($line);

                if ($entry === null || ! $this->matches($entry, $filters)) {
                    continue;
                }

                $results[] = $entry;

                if (count($results) >= $limit) {
                    return $results;
                }
            }
        }

        return $results;
    }

    /**
     * @return list<string> newest first
     */
    private function files(): array
    {
        $configured = config('observability.explorer.log_path');

        if (is_string($configured) && $configured !== '') {
            return is_file($configured) ? [$configured] : [];
        }

        $files = glob(storage_path('logs/observability-*.log')) ?: [];
        rsort($files);

        return array_slice($files, 0, 2);
    }

    /**
     * @return list<string>
     */
    private function tail(string $file): array
    {
        $bytes = max(1024, (int) config('observability.explorer.log_tail_bytes', 5_242_880));
        $size = (int) filesize($file);
        $handle = @fopen($file, 'rb');

        if ($handle === false) {
            return [];
        }

        try {
            $offset = max(0, $size - $bytes);
            fseek($handle, $offset);
            $chunk = (string) stream_get_contents($handle);
        } finally {
            fclose($handle);
        }

        $lines = explode("\n", $chunk);

        // The first line of a partial read is cut in the middle.
        if ($offset > 0) {
            array_shift($lines);
        }

        return array_values(array_filter($lines, static fn (string $line): bool => trim($line) !== ''));
    }

    /**
     * @return array<string, mixed>|null
     */
    private function parse(string $line): ?array
    {
        try {
            $decoded = json_decode($line, true, 16, JSON_THROW_ON_ERROR);
        } catch (Throwable) {
            return null;
        }

        if (! is_array($decoded)) {
            return null;
        }

        $extra = is_array($decoded['extra'] ?? null) ? $decoded['extra'] : [];

        return [
            'timestamp' => $decoded['datetime'] ?? null,
            'level' => strtolower((string) ($decoded['level_name'] ?? '')),
            'message' => (string) ($decoded['message'] ?? ''),
            'correlation_id' => $extra['correlation_id'] ?? null,
            'trace_id' => $extra['trace_id'] ?? null,
            'span_id' => $extra['span_id'] ?? null,
            'tenant_id' => $extra['tenant_id'] ?? null,
            'user_id' => $extra['user_id'] ?? null,
            'route' => $extra['route'] ?? null,
            'duration_ms' => $extra['duration_ms'] ?? null,
            'memory_mb' => $extra['memory_mb'] ?? null,
            'context' => is_array($decoded['context'] ?? null) ? $decoded['context'] : [],
        ];
    }

    /**
     * @param  array<string, mixed>  $entry
     * @param  array<string, mixed>  $filters
     */
    private function matches(array $entry, array $filters): bool
    {
        foreach (['correlation_id', 'trace_id', 'tenant_id'] as $field) {
            if (($filters[$field] ?? null) !== null && $filters[$field] !== '' && $entry[$field] !== $filters[$field]) {
                return false;
            }
        }

        if (($filters['level'] ?? null) !== null && $filters['level'] !== '' && $entry['level'] !== strtolower((string) $filters['level'])) {
            return false;
        }

        if (($filters['text'] ?? null) !== null && $filters['text'] !== '' && ! str_contains(strtolower((string) $entry['message']), strtolower((string) $filters['text']))) {
            return false;
        }

        if (($filters['from'] ?? null) !== null || ($filters['to'] ?? null) !== null) {
            try {
                $at = Carbon::parse((string) $entry['timestamp']);
            } catch (Throwable) {
                return false;
            }

            if (($filters['from'] ?? null) instanceof Carbon && $at->lt($filters['from'])) {
                return false;
            }

            if (($filters['to'] ?? null) instanceof Carbon && $at->gt($filters['to'])) {
                return false;
            }
        }

        return true;
    }
}
