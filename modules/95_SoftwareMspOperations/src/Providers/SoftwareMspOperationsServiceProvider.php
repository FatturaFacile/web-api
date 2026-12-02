<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\ServiceManagement\Contracts\ExternalTimeCoverageInterface;
use Modules\ServiceManagement\Events\HelpdeskTicketChanged;
use Modules\SoftwareMspOperations\Application\Services\ContractRules;
use Modules\SoftwareMspOperations\Application\Services\MspTimeCoverage;
use Modules\SoftwareMspOperations\Application\Services\TicketLookup;
use Modules\SoftwareMspOperations\Console\DailyMaintenanceCommand;
use Modules\SoftwareMspOperations\Console\ScanSlaCommand;
use Modules\SoftwareMspOperations\Listeners\TicketSlaListener;
use Modules\SoftwareMspOperations\Models\CustomerItAsset;
use Modules\SoftwareMspOperations\Models\MspBillingLine;
use Modules\SoftwareMspOperations\Models\MspCloudSubscription;
use Modules\SoftwareMspOperations\Models\MspContract;
use Modules\SoftwareMspOperations\Models\MspDistributorInvoice;
use Modules\SoftwareMspOperations\Models\MspReleaseNote;
use Modules\SoftwareMspOperations\Models\MspSlaCredit;
use Modules\SoftwareMspOperations\Models\MspTicketSla;
use Modules\SoftwareMspOperations\Models\SlaPolicyMatrix;
use Modules\SoftwareMspOperations\Models\SubscriptionSeatEvent;
use Modules\SoftwareMspOperations\Models\TicketTimeDeduction;
use Modules\SoftwareMspOperations\Policies\MspPolicy;

/**
 * Mod 281 — software house, system integrator and MSP operations: prepaid-hours (Monte Ore) contracts with the immutable deduction ledger and the renewal
 * quote, SLA matrices with pausable timers and service credits, cloud / SaaS subscriptions with daily pro-rata and distributor reconciliation, the customer
 * CMDB, release notes, the executive KPIs and the customer portal views (Issue #527).
 */
final class SoftwareMspOperationsServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        // The helpdesk time logger asks this arrangement first: a ticket of a customer with a prepaid-hours contract is deducted from it.
        $this->app->bind(ExternalTimeCoverageInterface::class, MspTimeCoverage::class);
        $this->app->singleton(ContractRules::class);
        // One lookup per request: the lists ask for the number of every ticket of a page.
        $this->app->singleton(TicketLookup::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            MspContract::class, TicketTimeDeduction::class, SlaPolicyMatrix::class, MspTicketSla::class, MspSlaCredit::class, MspCloudSubscription::class,
            SubscriptionSeatEvent::class, MspBillingLine::class, MspDistributorInvoice::class, CustomerItAsset::class, MspReleaseNote::class,
        ] as $model) {
            Gate::policy($model, MspPolicy::class);
        }

        Event::listen(HelpdeskTicketChanged::class, TicketSlaListener::class);

        if ($this->app->runningInConsole()) {
            $this->commands([ScanSlaCommand::class, DailyMaintenanceCommand::class]);
        }
    }
}
