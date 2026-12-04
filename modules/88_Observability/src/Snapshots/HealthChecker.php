<?php

declare(strict_types=1);

namespace Modules\Observability\Snapshots;

use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Throwable;

/**
 * Liveness probes of the application dependencies the platform cannot run without: the database and the cache store.
 */
final class HealthChecker
{
    /**
     * @return array{db: bool, cache: bool, failures: int}
     */
    public function check(): array
    {
        $db = $this->probe(static function (): void {
            DB::select('select 1');
        });

        $cache = $this->probe(static function (): void {
            $key = 'obs:health:'.getmypid();
            Cache::put($key, 1, 10);

            if (Cache::get($key) !== 1) {
                throw new \RuntimeException('cache read-back failed');
            }

            Cache::forget($key);
        });

        return ['db' => $db, 'cache' => $cache, 'failures' => ($db ? 0 : 1) + ($cache ? 0 : 1)];
    }

    private function probe(callable $probe): bool
    {
        try {
            $probe();

            return true;
        } catch (Throwable) {
            return false;
        }
    }
}
