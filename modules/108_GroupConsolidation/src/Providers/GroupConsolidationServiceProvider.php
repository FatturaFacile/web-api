<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\GroupConsolidation\Application\Services\ConsolidationDictionary;
use Modules\GroupConsolidation\Models\ConsAccountMapping;
use Modules\GroupConsolidation\Models\ConsAuditEvent;
use Modules\GroupConsolidation\Models\ConsCurrencyTranslationRun;
use Modules\GroupConsolidation\Models\ConsEliminationJournal;
use Modules\GroupConsolidation\Models\ConsEliminationJournalLine;
use Modules\GroupConsolidation\Models\ConsExchangeRate;
use Modules\GroupConsolidation\Models\ConsGoodwillSchedule;
use Modules\GroupConsolidation\Models\ConsInventoryProfitElimination;
use Modules\GroupConsolidation\Models\ConsPerimeter;
use Modules\GroupConsolidation\Models\ConsReportingPackage;
use Modules\GroupConsolidation\Models\ConsReportingPackageLine;
use Modules\GroupConsolidation\Models\ConsSubsidiaryNode;
use Modules\GroupConsolidation\Policies\GroupConsolidationPolicy;

/**
 * Mod 383 — multi-company and multi-currency group consolidation (CHF / EUR): ownership tree with effective ownership over multi-tier holdings, current
 * rate translation with the Cumulative Translation Adjustment, four-phase automatic intercompany eliminations (reciprocal balances, unrealized profit and
 * deferred taxes, investment / goodwill / minority interests), consolidated statements and Excel / XBRL exports (OIC 17, Swiss GAAP FER 30, IFRS 10)
 * (Issue #629).
 */
final class GroupConsolidationServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        // One dictionary per request: the exports and the journal texts ask for many labels.
        $this->app->singleton(ConsolidationDictionary::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            ConsPerimeter::class, ConsSubsidiaryNode::class, ConsExchangeRate::class, ConsAccountMapping::class, ConsReportingPackage::class,
            ConsReportingPackageLine::class, ConsCurrencyTranslationRun::class, ConsEliminationJournal::class, ConsEliminationJournalLine::class,
            ConsGoodwillSchedule::class, ConsInventoryProfitElimination::class, ConsAuditEvent::class,
        ] as $model) {
            Gate::policy($model, GroupConsolidationPolicy::class);
        }
    }
}
