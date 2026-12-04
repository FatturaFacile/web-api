<?php

declare(strict_types=1);

namespace Modules\Observability\Metrics;

use Illuminate\Cache\Events\CacheHit;
use Illuminate\Cache\Events\CacheMissed;
use Illuminate\Support\Facades\Event;
use Throwable;

/**
 * Cache hit / miss counters. The listeners only bump process-local integers (the metrics registry itself lives on the cache, so recording straight
 * into it would re-enter the cache events); the totals reach the registry once, when the unit of work terminates.
 */
final class CacheStatsCollector
{
    private static int $hits = 0;

    private static int $misses = 0;

    private static bool $flushing = false;

    private static bool $registered = false;

    public function register(): void
    {
        if (self::$registered) {
            return;
        }

        self::$registered = true;

        Event::listen(CacheHit::class, static function (CacheHit $event): void {
            if (! self::$flushing && ! str_starts_with($event->key, 'obs:')) {
                self::$hits++;
            }
        });

        Event::listen(CacheMissed::class, static function (CacheMissed $event): void {
            if (! self::$flushing && ! str_starts_with($event->key, 'obs:')) {
                self::$misses++;
            }
        });
    }

    public function flush(MetricsRegistry $registry): void
    {
        $hits = self::$hits;
        $misses = self::$misses;
        self::$hits = 0;
        self::$misses = 0;

        if ($hits === 0 && $misses === 0) {
            return;
        }

        self::$flushing = true;

        try {
            if ($hits > 0) {
                $registry->increment(MetricCatalog::CACHE_OPERATIONS, ['result' => 'hit'], $hits);
            }

            if ($misses > 0) {
                $registry->increment(MetricCatalog::CACHE_OPERATIONS, ['result' => 'miss'], $misses);
            }
        } catch (Throwable) {
            // metrics are best effort
        } finally {
            self::$flushing = false;
        }
    }

    /**
     * Test helper: forgets the pending counts and the registration state.
     */
    public static function reset(): void
    {
        self::$hits = 0;
        self::$misses = 0;
        self::$flushing = false;
    }
}
