<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Providers;

use Illuminate\Console\Scheduling\Schedule;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\PagoPaEbillHub\Console\MaintainPagoPaEbillHubCommand;
use Modules\PagoPaEbillHub\Listeners\TriggerFallbackOnEbillRejected;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\PagoPaEbillHub\Models\EbillPostalDispatch;
use Modules\PagoPaEbillHub\Models\EbillRecipientSubscription;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaFdrFlow;
use Modules\PagoPaEbillHub\Models\PagoPaFdrFlowItem;
use Modules\PagoPaEbillHub\Models\PagoPaInstallment;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;
use Modules\PagoPaEbillHub\Models\PagoPaRtReceipt;
use Modules\PagoPaEbillHub\Policies\HubPolicy;
use Modules\SwissEbill\Domain\Events\EbillRejected;
use Modules\SwissEbill\Models\EbillTransmission;

/**
 * Mod 351 — PagoPA national node (payment notices with IUV, GPD/ACA debt positions, RT receipts, FDR reporting flows with three-way bank reconciliation) and
 * the Swiss multi-biller eBill hub (one SIX Paynet / PostFinance biller per operating company, recipient discovery, QR-bill fallback) (Issue #597).
 */
final class PagoPaEbillHubServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'pagopa_hub');

        foreach ([
            PagoPaIntermediaryConfig::class, PagoPaDebtPosition::class, PagoPaInstallment::class, PagoPaRtReceipt::class, PagoPaFdrFlow::class, PagoPaFdrFlowItem::class,
            EbillBillerProfile::class, EbillRecipientSubscription::class, EbillPostalDispatch::class,
        ] as $model) {
            Gate::policy($model, HubPolicy::class);
        }

        // The Mod 283 transmission is shared with the hub: the biller profile of a transmission is a relation, and the hub authorises through the profile.
        EbillTransmission::resolveRelationUsing('billerProfile', static fn (EbillTransmission $transmission): BelongsTo => $transmission->belongsTo(EbillBillerProfile::class, 'biller_profile_id'));

        Event::listen(EbillRejected::class, TriggerFallbackOnEbillRejected::class);

        if ($this->app->runningInConsole()) {
            $this->commands([MaintainPagoPaEbillHubCommand::class]);
        }

        $this->callAfterResolving(Schedule::class, static function (Schedule $schedule): void {
            $schedule->command('pagopa-ebill:maintain')->dailyAt('04:30')->withoutOverlapping()->onOneServer();
        });
    }
}
