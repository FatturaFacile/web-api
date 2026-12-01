<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Providers;

use Illuminate\Contracts\Debug\ExceptionHandler;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\MultiBranch\Application\Contracts\PriceCurrencyConverter;
use Modules\MultiBranch\Application\Services\ActiveBranchContext;
use Modules\MultiBranch\Application\Services\BranchDictionary;
use Modules\MultiBranch\Application\Services\TaxEnginePriceCurrencyConverter;
use Modules\MultiBranch\Domain\Compliance\ComplianceStrategyResolver;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Models\Art36InternalTransfer;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use Modules\MultiBranch\Models\GeographicPriceListItemOverride;
use Modules\MultiBranch\Models\GeographicRegionalPriceList;
use Modules\MultiBranch\Models\SectionalDocumentSequence;
use Modules\MultiBranch\Models\SeparateVatActivityArt36;
use Modules\MultiBranch\Models\UserBranchAssignment;
use Modules\MultiBranch\Policies\MultiBranchPolicy;

/**
 * Mod 185 — multi-branch management (Issue #431): branches / local units (REA, ZEFIX-BUR), sectional document sequences with chronological continuity,
 * geographic price lists, separate VAT activities of Art. 36 DPR 633/72 and the branch scoping of the users (header `X-Active-Branch-Id`).
 */
final class MultiBranchServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(ComplianceStrategyResolver::class, static fn (): ComplianceStrategyResolver => ComplianceStrategyResolver::default());
        $this->app->singleton(BranchDictionary::class);
        $this->app->singleton(ActiveBranchContext::class);
        $this->app->bind(PriceCurrencyConverter::class, TaxEnginePriceCurrencyConverter::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([CompanyBranchLocation::class, SeparateVatActivityArt36::class, SectionalDocumentSequence::class, GeographicRegionalPriceList::class, GeographicPriceListItemOverride::class, UserBranchAssignment::class, Art36InternalTransfer::class] as $model) {
            Gate::policy($model, MultiBranchPolicy::class);
        }

        // A business rule violation is an RFC 7807 problem with the detail taken from the translation store (BRANCH.ERR.<code>).
        $this->callAfterResolving(ExceptionHandler::class, static function (ExceptionHandler $handler): void {
            if (! method_exists($handler, 'renderable')) {
                return;
            }

            $handler->renderable(static function (MultiBranchRuleViolation $violation, Request $request) {
                $dictionary = app(BranchDictionary::class);
                $scalars = array_filter($violation->context(), 'is_scalar');

                return response()->json([
                    'type' => 'https://httpstatuses.com/'.$violation->httpStatus(),
                    'title' => $violation->errorCode(),
                    'status' => $violation->httpStatus(),
                    'detail' => $dictionary->text($request->user()->locale ?? app()->getLocale(), 'BRANCH.ERR.'.$violation->errorCode(), $scalars),
                    'code' => $violation->errorCode(),
                ] + ($violation->context() === [] ? [] : ['context' => $violation->context()]), $violation->httpStatus(), ['Content-Type' => 'application/problem+json']);
            });
        });
    }
}
