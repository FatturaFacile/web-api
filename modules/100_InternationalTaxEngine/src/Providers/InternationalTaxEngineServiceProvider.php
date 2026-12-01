<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\InternationalTaxEngine\Application\Services\EloquentVatRateCatalog;
use Modules\InternationalTaxEngine\Application\Services\ExchangeRateService;
use Modules\InternationalTaxEngine\Application\Services\RuleRepository;
use Modules\InternationalTaxEngine\Application\Services\TaxEngineDictionary;
use Modules\InternationalTaxEngine\Domain\Contracts\VatRateCatalog;
use Modules\InternationalTaxEngine\Domain\Services\CrossBorderStrategyResolver;
use Modules\InternationalTaxEngine\Domain\Services\ProRataSplitCalculator;
use Modules\InternationalTaxEngine\Domain\Strategies\ChEstvTimeSplitAndMailOrderRegimeStrategy;
use Modules\InternationalTaxEngine\Domain\Strategies\ItSdiNatureOssIntrastatStrategy;
use Modules\InternationalTaxEngine\Models\CompanyTaxSetting;
use Modules\InternationalTaxEngine\Models\CrossBorderTransaction;
use Modules\InternationalTaxEngine\Models\ExchangeRate;
use Modules\InternationalTaxEngine\Models\OssReturn;
use Modules\InternationalTaxEngine\Models\TaxDeterminationRule;
use Modules\InternationalTaxEngine\Models\VatCode;
use Modules\InternationalTaxEngine\Policies\TaxEnginePolicy;

/**
 * Mod 184 — international tax rules engine: time-versioned VAT / MWST rates of Switzerland and the EU-27, the prioritised cross-border decision matrix
 * with the Swiss (AFC / ESTV) and Italian (SDI Natura, OSS, Intrastat) compliance strategies, the pro rata temporis split at rate changes, the OSS / IOSS
 * quarterly returns and the Swiss mail-order regime (Issue #430).
 */
final class InternationalTaxEngineServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        // Per request: the catalogue, the rules and the texts are read once and memoised.
        $this->app->scoped(VatRateCatalog::class, EloquentVatRateCatalog::class);
        $this->app->scoped(RuleRepository::class);
        $this->app->scoped(TaxEngineDictionary::class);
        $this->app->scoped(ExchangeRateService::class);

        $this->app->singleton(CrossBorderStrategyResolver::class, static function ($app): CrossBorderStrategyResolver {
            $calculator = $app->make(ProRataSplitCalculator::class);

            // The Swiss strategy first: it owns the Swiss sellers and the mail-order regime; the Italian / EU strategy takes everything else.
            return new CrossBorderStrategyResolver([new ChEstvTimeSplitAndMailOrderRegimeStrategy($calculator), new ItSdiNatureOssIntrastatStrategy($calculator)]);
        });
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([VatCode::class, TaxDeterminationRule::class, CompanyTaxSetting::class, CrossBorderTransaction::class, OssReturn::class, ExchangeRate::class] as $model) {
            Gate::policy($model, TaxEnginePolicy::class);
        }
    }
}
