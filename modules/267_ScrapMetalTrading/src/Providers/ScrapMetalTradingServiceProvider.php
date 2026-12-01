<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Providers;

use Illuminate\Support\ServiceProvider;
use Modules\ScrapMetalTrading\Console\Commands\SyncLmeQuotesCommand;

class ScrapMetalTradingServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        //
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__ . '/../../routes/api.php');

        if ($this->app->runningInConsole()) {
            $this->commands([
                SyncLmeQuotesCommand::class,
            ]);
        }
    }
}
