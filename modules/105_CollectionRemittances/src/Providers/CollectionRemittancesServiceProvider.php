<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\CollectionRemittances\Console\SettleMaturedRemittancesCommand;
use Modules\CollectionRemittances\Domain\Strategies\BankingCollectionStrategyResolver;
use Modules\CollectionRemittances\Models\BankCreditLine;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;
use Modules\CollectionRemittances\Models\CollectionRemittanceItem;
use Modules\CollectionRemittances\Models\CustomerCollectionRating;
use Modules\CollectionRemittances\Models\DirectDebitMandate;
use Modules\CollectionRemittances\Models\PenaltyDebitNote;
use Modules\CollectionRemittances\Models\ReopenedInstallment;
use Modules\CollectionRemittances\Models\ReturnReasonCode;
use Modules\CollectionRemittances\Models\UnpaidReturnAndRecall;
use Modules\CollectionRemittances\Policies\CollectionPolicy;

/**
 * Mod 146 — collection remittances (Issue #392): Ri.Ba. CBI, SEPA Direct Debit (Core / B2B), SIX LSV+ and PostFinance BDD, invoice advance (SBF) and
 * factoring, with the bank credit lines (castelletto), the direct debit mandates and the unpaid returns / R-transactions.
 */
final class CollectionRemittancesServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(BankingCollectionStrategyResolver::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            DirectDebitMandate::class, BankCreditLine::class, CollectionRemittanceBatch::class, CollectionRemittanceItem::class, UnpaidReturnAndRecall::class,
            ReopenedInstallment::class, PenaltyDebitNote::class, CustomerCollectionRating::class, ReturnReasonCode::class,
        ] as $model) {
            Gate::policy($model, CollectionPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([SettleMaturedRemittancesCommand::class]);
        }
    }
}
