<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Providers;

use Illuminate\Support\ServiceProvider;

final class ProjectPortfolioServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        //
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
    }
}
