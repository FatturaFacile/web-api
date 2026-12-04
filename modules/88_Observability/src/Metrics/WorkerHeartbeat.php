<?php

declare(strict_types=1);

namespace Modules\Observability\Metrics;

use Illuminate\Contracts\Cache\Repository;
use Illuminate\Queue\Events\JobProcessing;
use Illuminate\Queue\Events\Looping;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Event;
use Throwable;

/**
 * Counts the live queue workers: every worker stamps a heartbeat when it polls a queue or starts a job; a worker silent for two minutes is gone.
 */
final class WorkerHeartbeat
{
    public const string KEY = 'obs:workers';

    public const int TTL_SECONDS = 120;

    private static float $lastBeat = 0.0;

    private static bool $registered = false;

    public function register(): void
    {
        if (self::$registered) {
            return;
        }

        self::$registered = true;
        Event::listen(Looping::class, fn () => $this->beat());
        Event::listen(JobProcessing::class, fn () => $this->beat());
    }

    /**
     * Throttled to one cache write every ten seconds per worker.
     */
    public function beat(?Repository $store = null): void
    {
        $now = microtime(true);

        if ($now - self::$lastBeat < 10.0) {
            return;
        }

        self::$lastBeat = $now;

        try {
            $store ??= $this->store();
            $workers = $this->live($store, (int) $now);
            $workers[(string) gethostname().':'.getmypid()] = (int) $now;
            $store->put(self::KEY, $workers, self::TTL_SECONDS * 3);
        } catch (Throwable) {
            // heartbeat is best effort
        }
    }

    public function active(?Repository $store = null): int
    {
        try {
            return count($this->live($store ?? $this->store(), time()));
        } catch (Throwable) {
            return 0;
        }
    }

    /**
     * @return array<string, int>
     */
    private function live(Repository $store, int $now): array
    {
        $workers = $store->get(self::KEY, []);

        if (! is_array($workers)) {
            return [];
        }

        return array_filter($workers, static fn ($seen): bool => is_int($seen) && $now - $seen <= self::TTL_SECONDS);
    }

    private function store(): Repository
    {
        $name = config('observability.metrics.store');

        return is_string($name) && $name !== '' ? Cache::store($name) : Cache::store();
    }

    public static function reset(): void
    {
        self::$lastBeat = 0.0;
    }
}
