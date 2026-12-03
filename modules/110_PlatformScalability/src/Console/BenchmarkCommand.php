<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Console;

use App\Models\Tenant;
use App\Models\User;
use Illuminate\Console\Command;
use Illuminate\Contracts\Http\Kernel;
use Illuminate\Http\Request;
use Laravel\Sanctum\Sanctum;
use Modules\PlatformScalability\Support\Percentile;

/**
 * php artisan scalability:benchmark --tenant=<id> --user=<id> [--iterations=30]: drives the endpoints of config/scalability.php (benchmark.endpoints)
 * through the HTTP kernel of this process against the data of the tenant (load it first with scalability:seed-volume), and compares the p95 latency
 * and the query count of every endpoint with the performance budget of its class. Exit code 1 when a budget is exceeded, so a pipeline can gate on it.
 * The first request of every endpoint is a warm-up and is not measured.
 */
final class BenchmarkCommand extends Command
{
    protected $signature = 'scalability:benchmark {--tenant= : Tenant id} {--user= : User id (member of the tenant)} {--iterations= : Measured requests per endpoint}';

    protected $description = 'Measures p95 latency and query counts of the key endpoints against the performance budgets';

    public function handle(Kernel $kernel): int
    {
        $tenant = Tenant::query()->withoutGlobalScopes()->find((string) $this->option('tenant'));
        $user = User::query()->withoutGlobalScopes()->find((string) $this->option('user'));

        if (! $tenant instanceof Tenant || ! $user instanceof User) {
            $this->error('Pass an existing tenant and a user of that tenant: --tenant=<id> --user=<id>.');

            return self::FAILURE;
        }

        $iterations = max(5, (int) ($this->option('iterations') ?: config('scalability.benchmark.iterations', 30)));
        $rows = [];
        $failed = false;

        Sanctum::actingAs($user);

        foreach ((array) config('scalability.benchmark.endpoints', []) as $endpoint) {
            $budget = (array) config('scalability.budgets.classes.'.$endpoint['class'], []);
            $times = [];
            $queries = 0;
            $statusOk = true;

            for ($i = 0; $i <= $iterations; $i++) {
                $request = Request::create((string) $endpoint['path'], 'GET', [], [], [], ['HTTP_ACCEPT' => 'application/json', 'HTTP_X_TENANT_ID' => (string) $tenant->getKey()]);
                $start = hrtime(true);
                $response = $kernel->handle($request);
                $elapsed = (hrtime(true) - $start) / 1_000_000;
                $kernel->terminate($request, $response);

                if ($i === 0) {
                    continue;
                }

                $statusOk = $statusOk && $response->getStatusCode() < 400;
                $times[] = $elapsed;
                $queries = max($queries, (int) $response->headers->get('X-Perf-Queries', '0'));
            }

            $p95 = Percentile::of($times, 95);
            $ok = $statusOk && $p95 <= (float) ($budget['p95_ms'] ?? PHP_INT_MAX) && $queries <= (int) ($budget['max_queries'] ?? PHP_INT_MAX);
            $failed = $failed || ! $ok;
            $rows[] = [$endpoint['name'], $endpoint['class'], round(Percentile::of($times, 50), 1), round($p95, 1), $budget['p95_ms'] ?? '-', $queries, $budget['max_queries'] ?? '-', $ok ? 'ok' : 'OVER BUDGET'];
        }

        $this->table(['Endpoint', 'Class', 'p50 ms', 'p95 ms', 'Budget p95', 'Queries', 'Budget queries', 'Result'], $rows);

        return $failed ? self::FAILURE : self::SUCCESS;
    }
}
