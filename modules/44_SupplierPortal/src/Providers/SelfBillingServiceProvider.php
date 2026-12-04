<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Providers;

use App\Contracts\Sdi\SdiNotificationHandler;
use Illuminate\Console\Scheduling\Schedule;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\SupplierPortal\SelfBilling\Console\GenerateSelfBillingRunsCommand;
use Modules\SupplierPortal\SelfBilling\Contracts\SalSourceInterface;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Modules\SupplierPortal\SelfBilling\Policies\SelfBillingPolicy;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingSdiNotificationHandler;
use Modules\SupplierPortal\SelfBilling\Sources\ConstructionSalSource;

/**
 * Wiring of the SelfBilling part of the supplier portal: routes, policy, the scheduled generation of the runs, the view
 * namespace of the credit document and the binding of the SAL source.
 */
final class SelfBillingServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->bind(SalSourceInterface::class, ConstructionSalSource::class);
        $this->app->tag([SelfBillingSdiNotificationHandler::class], SdiNotificationHandler::TAG);
    }

    public function boot(): void
    {
        $this->loadViewsFrom(__DIR__.'/../../resources/views/self-billing', 'self-billing');

        $this->app->booted(function (): void {
            $this->loadRoutesFrom(__DIR__.'/../../routes/self_billing.php');
        });

        foreach ([SelfBillingAgreement::class, SelfBillingRun::class] as $model) {
            Gate::policy($model, SelfBillingPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([GenerateSelfBillingRunsCommand::class]);
        }

        $this->callAfterResolving(Schedule::class, function (Schedule $schedule): void {
            $schedule->command('self-billing:generate-runs')->dailyAt((string) config('self_billing.schedule_time', '04:40'))->withoutOverlapping()->onOneServer();
        });
    }
}
