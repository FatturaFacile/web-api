<?php

declare(strict_types=1);

namespace Modules\Esterometro\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\Esterometro\Console\Commands\CheckEsterometroDeadlinesCommand;
use Modules\Esterometro\Listeners\CreateSplafonamentoDraftListener;
use Modules\Esterometro\Listeners\PassiveInvoiceSelfInvoiceListener;
use Modules\Esterometro\Listeners\SyncSelfInvoiceFromSdiReceiptListener;
use Modules\Esterometro\Models\SelfInvoice;
use Modules\Esterometro\Policies\SelfInvoicePolicy;
use Modules\GeneralLedger\Events\PassiveInvoicePostedEvent;
use Modules\ItalianVat\Events\PlafondExceeded;
use Modules\SDI\Events\SdiEnvelopeReceiptApplied;

final class EsterometroServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        //
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        Gate::policy(SelfInvoice::class, SelfInvoicePolicy::class);

        Event::listen(PassiveInvoicePostedEvent::class, PassiveInvoiceSelfInvoiceListener::class);
        Event::listen(PlafondExceeded::class, CreateSplafonamentoDraftListener::class);
        Event::listen(SdiEnvelopeReceiptApplied::class, SyncSelfInvoiceFromSdiReceiptListener::class);

        if ($this->app->runningInConsole()) {
            $this->commands([
                CheckEsterometroDeadlinesCommand::class,
            ]);
        }
    }
}
