<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\BulkOperations\Policies\BulkOperationsPolicy;
use Modules\BulkOperations\Services\BulkMessages;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;

/**
 * Mod 104 — Bulk import / export, data quality and reversible bulk updates (Issue #279, parent #253).
 */
final class BulkOperationsServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(BulkEntityRegistry::class);
        $this->app->scoped(BulkMessages::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        Gate::define(BulkOperationsPolicy::ABILITY_ACCESS, [BulkOperationsPolicy::class, 'access']);
        Gate::define(BulkOperationsPolicy::ABILITY_ROLLBACK, [BulkOperationsPolicy::class, 'rollback']);
    }
}
