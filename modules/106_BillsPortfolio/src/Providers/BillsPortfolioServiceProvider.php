<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\BillsPortfolio\Events\EffectReturned;
use Modules\BillsPortfolio\Listeners\BlockCustomerCreditOnReturn;
use Modules\BillsPortfolio\Listeners\RecordCollectionRatingOnReturn;
use Modules\BillsPortfolio\Models\AccountDefault;
use Modules\BillsPortfolio\Models\BillDiscountList;
use Modules\BillsPortfolio\Models\BillDiscountListItem;
use Modules\BillsPortfolio\Models\EffectAllocation;
use Modules\BillsPortfolio\Models\EffectAttachment;
use Modules\BillsPortfolio\Models\EffectLifecycleEvent;
use Modules\BillsPortfolio\Models\PortfolioEffect;
use Modules\BillsPortfolio\Models\ProtestDossier;
use Modules\BillsPortfolio\Models\StampRule;
use Modules\BillsPortfolio\Policies\PortfolioPolicy;

/**
 * Mod 229 — bills of exchange and checks portfolio (Issue #475): cheques, pagherò, accepted drafts and payable bills with their lifecycle, the bank
 * presentation lists (discount, SBF, after collection, cheque deposit) with the castelletto, the endorsement, the renewal, and the recalls, unpaid
 * returns and protests with the credit block of the customer.
 */
final class BillsPortfolioServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            PortfolioEffect::class, EffectLifecycleEvent::class, EffectAllocation::class, EffectAttachment::class, BillDiscountList::class, BillDiscountListItem::class,
            ProtestDossier::class, StampRule::class, AccountDefault::class,
        ] as $model) {
            Gate::policy($model, PortfolioPolicy::class);
        }

        Event::listen(EffectReturned::class, [BlockCustomerCreditOnReturn::class, 'handle']);
        Event::listen(EffectReturned::class, [RecordCollectionRatingOnReturn::class, 'handle']);
    }
}
