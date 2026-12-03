<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Services;

use Closure;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Queue;
use Illuminate\Support\Facades\Storage;
use Throwable;

/**
 * Connectivity checks for load balancers and orchestrators: database, cache (write, read, atomic lock), queue connection and the shared storage disk.
 * Each check reports pass or fail and its duration; error details are never returned to the caller, only logged.
 */
final class HealthProbe
{
    /**
     * @return array{status: string, checks: array<string, array{status: string, ms: float}>}
     */
    public function readiness(): array
    {
        $checks = [
            'database' => $this->check(static function (): void {
                DB::connection()->select('select 1');
            }),
            'cache' => $this->check(static function (): void {
                $key = 'health:ready:'.bin2hex(random_bytes(4));
                Cache::put($key, 'ok', 10);

                if (Cache::pull($key) !== 'ok') {
                    throw new \RuntimeException('Cache read back failed.');
                }

                $lock = Cache::lock($key.':lock', 5);

                if (! $lock->get()) {
                    throw new \RuntimeException('Cache lock failed.');
                }

                $lock->release();
            }),
            'queue' => $this->check(static function (): void {
                Queue::connection()->size('default');
            }),
            'storage' => $this->check(static function (): void {
                Storage::disk((string) config('scalability.tasks.disk'))->directories();
            }),
        ];

        $failed = array_filter($checks, static fn (array $check): bool => $check['status'] !== 'ok');

        return ['status' => $failed === [] ? 'ok' : 'degraded', 'checks' => $checks];
    }

    /**
     * @param  Closure(): void  $probe
     * @return array{status: string, ms: float}
     */
    private function check(Closure $probe): array
    {
        $start = hrtime(true);

        try {
            $probe();
            $status = 'ok';
        } catch (Throwable $exception) {
            report($exception);
            $status = 'fail';
        }

        return ['status' => $status, 'ms' => round((hrtime(true) - $start) / 1_000_000, 2)];
    }
}
