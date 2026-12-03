<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Http\Middleware;

use App\Services\Tenancy\TenantContext;
use Closure;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Log;
use Modules\PlatformScalability\Support\QueryCounter;
use Symfony\Component\HttpFoundation\Response;

/**
 * Compares every API request with the performance budget of its class (config/scalability.php, budgets.classes): duration and number of SQL
 * statements. A request over budget is logged as a warning with the route, tenant, duration and query count (the N+1 and slow endpoint feed) and
 * flagged by the X-Perf-Budget header; Server-Timing and X-Perf-Queries are always sent so the benchmark and the browser tools can read them.
 * The class of a route is its `perf_class` default (read, write, cached, report); without one the HTTP method decides.
 */
final class MonitorPerformanceBudget
{
    public function __construct(private readonly QueryCounter $counter, private readonly TenantContext $tenants) {}

    /**
     * @param  Closure(Request): Response  $next
     */
    public function handle(Request $request, Closure $next): Response
    {
        if (! config('scalability.budgets.enabled', true)) {
            return $next($request);
        }

        $this->counter->reset();
        $start = hrtime(true);

        $response = $next($request);

        $milliseconds = (hrtime(true) - $start) / 1_000_000;
        $class = $this->classify($request);
        $budget = (array) config('scalability.budgets.classes.'.$class, []);
        $overTime = isset($budget['max_ms']) && $milliseconds > (float) $budget['max_ms'];
        $overQueries = isset($budget['max_queries']) && $this->counter->queries > (int) $budget['max_queries'];

        $response->headers->set('Server-Timing', 'app;dur='.round($milliseconds, 1).', db;dur='.round($this->counter->milliseconds, 1));
        $response->headers->set('X-Perf-Queries', (string) $this->counter->queries);
        $response->headers->set('X-Perf-Budget', $overTime || $overQueries ? 'exceeded' : 'ok');

        if ($overTime || $overQueries) {
            $channel = config('scalability.budgets.log_channel');
            $context = [
                'route' => $request->route()?->getName() ?? $request->path(),
                'method' => $request->method(),
                'class' => $class,
                'tenant_id' => $this->tenants->getTenantId(),
                'duration_ms' => round($milliseconds, 1),
                'queries' => $this->counter->queries,
                'max_ms' => $budget['max_ms'] ?? null,
                'max_queries' => $budget['max_queries'] ?? null,
            ];

            if (is_string($channel) && $channel !== '') {
                Log::channel($channel)->warning('performance budget exceeded', $context);
            } else {
                Log::warning('performance budget exceeded', $context);
            }
        }

        return $response;
    }

    private function classify(Request $request): string
    {
        $default = $request->route()?->defaults['perf_class'] ?? null;

        if (is_string($default) && config('scalability.budgets.classes.'.$default) !== null) {
            return $default;
        }

        return $request->isMethodSafe() ? 'read' : 'write';
    }
}
