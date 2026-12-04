<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Providers;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Events\QueryExecuted;
use Illuminate\Routing\Router;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\ServiceProvider;
use Modules\PlatformScalability\Console\BenchmarkCommand;
use Modules\PlatformScalability\Console\PruneTasksCommand;
use Modules\PlatformScalability\Console\SeedVolumeCommand;
use Modules\PlatformScalability\Console\StatelessAuditCommand;
use Modules\PlatformScalability\Handlers\ContactImportHandler;
use Modules\PlatformScalability\Handlers\ExportTaskHandler;
use Modules\PlatformScalability\Handlers\ProductImportHandler;
use Modules\PlatformScalability\Http\Middleware\EnforcePayloadGuardrails;
use Modules\PlatformScalability\Http\Middleware\EnforceTenantRateLimit;
use Modules\PlatformScalability\Http\Middleware\MonitorPerformanceBudget;
use Modules\PlatformScalability\Support\CacheInvalidationObserver;
use Modules\PlatformScalability\Support\DataSources;
use Modules\PlatformScalability\Support\QueryCounter;
use Modules\PlatformScalability\Support\TaskRegistry;
use Modules\PlatformScalability\Support\TenantCache;

/**
 * Mod 264 — performance, caching, asynchronous queues and horizontal scalability (Issue #264): the tenant scoped versioned cache with event driven
 * invalidation and stampede locks, tracked background tasks on dedicated queues (exports, imports, anything other modules register), streamed and
 * paged datasets, per tenant plan rate limits and quotas, payload guardrails, health and readiness probes, performance budgets and the benchmark.
 */
final class PlatformScalabilityServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(TenantCache::class);
        $this->app->singleton(QueryCounter::class);
        $this->app->singleton(DataSources::class);

        $this->app->singleton(TaskRegistry::class, function ($app): TaskRegistry {
            $registry = new TaskRegistry($app);
            $registry->register('export', ExportTaskHandler::class);
            $registry->register('import.contacts', ContactImportHandler::class);
            $registry->register('import.products', ProductImportHandler::class);

            return $registry;
        });
    }

    public function boot(Router $router): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        // Every statement counts toward the request budget; one listener per process, reset per request by the middleware.
        DB::listen(function (QueryExecuted $query): void {
            $this->app->make(QueryCounter::class)->record($query->time);
        });

        $router->prependMiddlewareToGroup('api', MonitorPerformanceBudget::class);
        $router->pushMiddlewareToGroup('tenant', EnforceTenantRateLimit::class);
        $router->pushMiddlewareToGroup('tenant', EnforcePayloadGuardrails::class);

        foreach ((array) config('scalability.cache.invalidate_on', []) as $model => $groups) {
            if (class_exists($model)) {
                $this->watch($model, new CacheInvalidationObserver($this->app->make(TenantCache::class), array_values((array) $groups)));
            }
        }

        if ($this->app->runningInConsole()) {
            $this->commands([BenchmarkCommand::class, PruneTasksCommand::class, SeedVolumeCommand::class, StatelessAuditCommand::class]);
        }
    }

    /**
     * Hooks an observer instance to the model events. Model::observe() with an instance registers only its class name, which the container would then have to
     * build without the cache groups the instance carries (and fail on the first write); the instance itself is bound here, and each notification runs after
     * the surrounding transaction commits (at once when there is none), so a rolled back write never invalidates.
     *
     * @param  class-string<Model>  $model
     */
    private function watch(string $model, CacheInvalidationObserver $observer): void
    {
        foreach (['saved', 'deleted', 'restored', 'forceDeleted'] as $event) {
            Event::listen('eloquent.'.$event.': '.$model, static function (Model $changed) use ($observer, $event): void {
                DB::afterCommit(static fn () => $observer->{$event}($changed));
            });
        }
    }
}
