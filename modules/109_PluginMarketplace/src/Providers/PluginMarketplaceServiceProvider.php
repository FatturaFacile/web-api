<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\PluginMarketplace\Application\Services\PluginCircuitBreaker;
use Modules\PluginMarketplace\Application\Services\PluginDictionary;
use Modules\PluginMarketplace\Application\Services\PluginHandlerRegistry;
use Modules\PluginMarketplace\Application\Services\PluginSandboxExecutor;
use Modules\PluginMarketplace\Console\CreatePluginScaffoldCommand;
use Modules\PluginMarketplace\Domain\Repositories\MarketplaceCatalogRepository;
use Modules\PluginMarketplace\Domain\Repositories\PluginExecutionAuditRepository;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;
use Modules\PluginMarketplace\Domain\Services\CircuitBreakerPolicy;
use Modules\PluginMarketplace\Domain\Services\SemVerCompatibilityChecker;
use Modules\PluginMarketplace\Domain\ValueObjects\SemVer;
use Modules\PluginMarketplace\Events\PluginHookTriggered;
use Modules\PluginMarketplace\Infrastructure\Persistence\EloquentMarketplaceCatalogRepository;
use Modules\PluginMarketplace\Infrastructure\Persistence\EloquentPluginExecutionAuditRepository;
use Modules\PluginMarketplace\Infrastructure\Persistence\EloquentTenantInstalledPluginRepository;
use Modules\PluginMarketplace\Listeners\DispatchPluginHook;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;
use Modules\PluginMarketplace\Models\PluginAppliedMigration;
use Modules\PluginMarketplace\Models\PluginExecutionAudit;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;
use Modules\PluginMarketplace\Policies\PluginPolicy;

/**
 * Mod 106 — plugin framework and extension marketplace (Issue #256): signed plugin manifests, sandboxed execution with a circuit breaker, typed extension
 * points, per-company installation with encrypted settings, localization bundles and the web client slots.
 */
final class PluginMarketplaceServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(PluginDictionary::class);
        $this->app->alias(PluginDictionary::class, 'plugins.dictionary');
        $this->app->singleton(PluginHandlerRegistry::class);

        $this->app->bind(MarketplaceCatalogRepository::class, EloquentMarketplaceCatalogRepository::class);
        $this->app->bind(TenantInstalledPluginRepository::class, EloquentTenantInstalledPluginRepository::class);
        $this->app->bind(PluginExecutionAuditRepository::class, EloquentPluginExecutionAuditRepository::class);

        $this->app->singleton(CircuitBreakerPolicy::class, static fn (): CircuitBreakerPolicy => new CircuitBreakerPolicy(
            max(1, (int) config('plugins.circuit_breaker.failure_threshold', 5)),
            max(0, (int) config('plugins.circuit_breaker.cooldown_seconds', 300)),
        ));

        $this->app->singleton(SemVerCompatibilityChecker::class, static function (): SemVerCompatibilityChecker {
            $version = ltrim((string) config('plugins.core_version', '1.0.0'), 'vV');

            return new SemVerCompatibilityChecker(SemVer::isValid($version) ? $version : '1.0.0');
        });

        $this->app->bind(PluginSandboxExecutor::class, static fn ($app): PluginSandboxExecutor => new PluginSandboxExecutor(
            $app->make(PluginHandlerRegistry::class),
            $app->make(PluginCircuitBreaker::class),
            $app->make(PluginExecutionAuditRepository::class),
            max(100, (int) config('plugins.sandbox.timeout_ms', 5000)),
        ));
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([MarketplacePluginManifest::class, TenantInstalledPlugin::class, PluginExecutionAudit::class, PluginAppliedMigration::class] as $model) {
            Gate::policy($model, PluginPolicy::class);
        }

        Event::listen(PluginHookTriggered::class, DispatchPluginHook::class);

        if ($this->app->runningInConsole()) {
            $this->commands([CreatePluginScaffoldCommand::class]);
        }
    }
}
