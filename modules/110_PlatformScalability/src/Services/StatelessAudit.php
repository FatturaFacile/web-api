<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Services;

/**
 * Verifies that the application keeps no state on the container: the session store, the cache store, the queue connection and the file disks must
 * be shared services (database, Redis, S3 and the like), never the local filesystem, the process memory or the synchronous queue. Local development
 * may use them, so the audit only fails (strict) in production.
 */
final class StatelessAudit
{
    /**
     * @return list<array{component: string, driver: string, stateless: bool}>
     */
    public function run(): array
    {
        $forbidden = (array) config('scalability.stateless.forbidden', []);
        $cacheStore = (string) config('cache.default');
        $defaultDisk = (string) config('filesystems.default');
        $taskDisk = (string) config('scalability.tasks.disk');
        $queue = (string) config('queue.default');

        $rows = [
            ['component' => 'session', 'driver' => (string) config('session.driver'), 'bad' => (array) ($forbidden['session'] ?? [])],
            ['component' => 'cache', 'driver' => (string) config('cache.stores.'.$cacheStore.'.driver', $cacheStore), 'bad' => (array) ($forbidden['cache'] ?? [])],
            ['component' => 'queue', 'driver' => (string) config('queue.connections.'.$queue.'.driver', $queue), 'bad' => (array) ($forbidden['queue'] ?? [])],
            ['component' => 'filesystem', 'driver' => (string) config('filesystems.disks.'.$defaultDisk.'.driver', $defaultDisk), 'bad' => (array) ($forbidden['filesystem'] ?? [])],
            ['component' => 'task-disk', 'driver' => (string) config('filesystems.disks.'.$taskDisk.'.driver', $taskDisk), 'bad' => (array) ($forbidden['filesystem'] ?? [])],
        ];

        return array_map(static fn (array $row): array => ['component' => $row['component'], 'driver' => $row['driver'], 'stateless' => ! in_array($row['driver'], $row['bad'], true)], $rows);
    }

    public function passes(): bool
    {
        foreach ($this->run() as $row) {
            if (! $row['stateless']) {
                return false;
            }
        }

        return true;
    }
}
