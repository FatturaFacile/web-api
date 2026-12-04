<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Providers;

use Illuminate\Console\Scheduling\Schedule;
use Illuminate\Support\ServiceProvider;
use Modules\ArubaEInvoicing\Console\ArubaSyncCommand;
use Modules\ArubaEInvoicing\Console\ArubaTokenHealthCommand;
use Modules\ArubaEInvoicing\Infrastructure\ArubaRateLimiter;

/**
 * Aruba Fatturazione Elettronica API v2: per-tenant connection (demo and production), uploads and SDI monitor of the sent invoices, received invoices
 * with the buyer outcome, notifications, downloads, financial communications, linked companies, callbacks and the demo SDI simulator.
 */
final class ArubaEInvoicingServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        // One limiter per process: the per-IP and hourly counters live in the cache, shared by every worker.
        $this->app->singleton(ArubaRateLimiter::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        if ($this->app->runningInConsole()) {
            $this->commands([ArubaSyncCommand::class, ArubaTokenHealthCommand::class]);
        }

        $this->callAfterResolving(Schedule::class, function (Schedule $schedule): void {
            $schedule->command('aruba:sync')->everyFifteenMinutes()->withoutOverlapping()->onOneServer();
            $schedule->command('aruba:token-health')->everyTenMinutes()->withoutOverlapping()->onOneServer();
        });
    }
}
