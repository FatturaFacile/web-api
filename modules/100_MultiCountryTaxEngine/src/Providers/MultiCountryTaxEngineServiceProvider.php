<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Providers;

use Illuminate\Support\ServiceProvider;

final class MultiCountryTaxEngineServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        //
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__ . '/../../routes/api.php');
    }
}
