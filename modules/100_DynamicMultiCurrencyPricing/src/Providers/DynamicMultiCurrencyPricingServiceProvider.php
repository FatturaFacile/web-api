<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\DynamicMultiCurrencyPricing\Application\Services\ForeignCurrencyMarginGateAdapter;
use Modules\DynamicMultiCurrencyPricing\Console\EvaluateFxCorridorsCommand;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceListItem;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorBreachProposal;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorRule;
use Modules\DynamicMultiCurrencyPricing\Models\MarginGuardAlert;
use Modules\DynamicMultiCurrencyPricing\Models\RoundingProfile;
use Modules\DynamicMultiCurrencyPricing\Policies\FxPricingPolicy;
use Modules\Pricing\Contracts\ForeignCurrencyMarginGate;

/**
 * Issue #455 — dynamic multi-currency price lists (CHF / EUR / USD / GBP): rounding profiles, price lists pegged to a base list or to the cost with an
 * FX corridor and guided bulk repricing, real-time margin protection of quotes and sales orders at today's spot rate, and the FX adjustment clause
 * of the quote PDF.
 */
final class DynamicMultiCurrencyPricingServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        // The pricing guardrail asks this gate before a quote is approved or accepted and before an order is confirmed.
        $this->app->bind(ForeignCurrencyMarginGate::class, ForeignCurrencyMarginGateAdapter::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([RoundingProfile::class, CurrencyPriceList::class, CurrencyPriceListItem::class, FxCorridorRule::class, FxCorridorBreachProposal::class, MarginGuardAlert::class] as $model) {
            Gate::policy($model, FxPricingPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([EvaluateFxCorridorsCommand::class]);
        }

    }
}
