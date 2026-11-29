<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\ElectronicsRepair\Console\SendUnclaimedRemindersCommand;
use Modules\ElectronicsRepair\Domain\Services\DealerPriceResolver;
use Modules\ElectronicsRepair\Listeners\WipeCredentialsOnInvoicePosted;
use Modules\ElectronicsRepair\Models\BuybackRecord;
use Modules\ElectronicsRepair\Models\DealerAccount;
use Modules\ElectronicsRepair\Models\DealerOrder;
use Modules\ElectronicsRepair\Models\LoanerDevice;
use Modules\ElectronicsRepair\Models\PartVariant;
use Modules\ElectronicsRepair\Models\QuoteUpdate;
use Modules\ElectronicsRepair\Models\RepairTicket;
use Modules\ElectronicsRepair\Models\RmaClaim;
use Modules\ElectronicsRepair\Models\TacModel;
use Modules\ElectronicsRepair\Models\TicketPart;
use Modules\ElectronicsRepair\Models\WipeLog;
use Modules\ElectronicsRepair\Policies\RepairPolicy;
use Modules\Invoicing\Events\InvoicePostedEvent;

/**
 * Mod 396 — smartphone, PC and electronics repair shops: IMEI / TAC intake, encrypted ephemeral unlock credentials with the GDPR / nLPD
 * auto-wipe, 20 point checklists, OEM / OLED part quality tiers with drawer stock and supplier RMA, loaners, microscope quotes approved by
 * a public link, B2B microsoldering dealers, the unclaimed-device reminders and the buyback deeds (Issue #642).
 */
final class ElectronicsRepairServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(DealerPriceResolver::class, static fn (): DealerPriceResolver => new DealerPriceResolver(
            (array) config('erepair.dealer_list_prices'),
            (array) config('erepair.dealer_tier_discount'),
        ));
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            RepairTicket::class, TicketPart::class, RmaClaim::class, PartVariant::class, LoanerDevice::class, DealerAccount::class, DealerOrder::class,
            BuybackRecord::class, QuoteUpdate::class, TacModel::class, WipeLog::class,
        ] as $model) {
            Gate::policy($model, RepairPolicy::class);
        }

        Event::listen(InvoicePostedEvent::class, WipeCredentialsOnInvoicePosted::class);

        if ($this->app->runningInConsole()) {
            $this->commands([SendUnclaimedRemindersCommand::class]);
        }
    }
}
