<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Providers;

use Illuminate\Contracts\Debug\ExceptionHandler;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\ReturnableTransportItems\Application\Services\DemurrageTermsService;
use Modules\ReturnableTransportItems\Application\Services\RtiDictionary;
use Modules\ReturnableTransportItems\Console\CalculateMonthlyDemurrageCommand;
use Modules\ReturnableTransportItems\Console\RefreshComplianceCommand;
use Modules\ReturnableTransportItems\Console\SendCustodyStatementsCommand;
use Modules\ReturnableTransportItems\Contracts\DepositVatRegimeResolver;
use Modules\ReturnableTransportItems\Domain\Exceptions\RtiRuleViolation;
use Modules\ReturnableTransportItems\Infrastructure\NullDepositVatRegimeResolver;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiCustodyBalance;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;
use Modules\ReturnableTransportItems\Models\RtiDemurrageBilling;
use Modules\ReturnableTransportItems\Models\RtiDemurrageRule;
use Modules\ReturnableTransportItems\Models\RtiDepositEntry;
use Modules\ReturnableTransportItems\Models\RtiPickupRequest;
use Modules\ReturnableTransportItems\Models\RtiSanitationCycle;
use Modules\ReturnableTransportItems\Models\RtiSerializedUnit;
use Modules\ReturnableTransportItems\Policies\RtiPolicy;

/**
 * Mod 234 — returnable transport items (Issue #480): serialized containers (IBC, cable reels, racks) and pool items (KLT, Gitterbox, CHEP / LPR / IFCO), the
 * custody ledger with FIFO matching, free days and demurrage, sanitation / allergen / ADR inspection interlock, monthly billing and the customer statement portal.
 */
final class ReturnableTransportItemsServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(RtiDictionary::class);
        $this->app->singleton(DemurrageTermsService::class);
        // The packaging compliance module supplies the real regime; without it deposits carry no regime.
        $this->app->bindIf(DepositVatRegimeResolver::class, NullDepositVatRegimeResolver::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'rti');

        foreach ([RtiContainerType::class, RtiSerializedUnit::class, RtiCustodyMovement::class, RtiCustodyBalance::class, RtiDemurrageRule::class, RtiSanitationCycle::class, RtiDemurrageBilling::class, RtiPickupRequest::class, RtiDepositEntry::class] as $model) {
            Gate::policy($model, RtiPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([CalculateMonthlyDemurrageCommand::class, SendCustodyStatementsCommand::class, RefreshComplianceCommand::class]);
        }

        // A business rule violation is an RFC 7807 problem with the detail taken from the translation store (RTI.ERR.<code>) and the structured context
        // (for a compliance block: the unit, its status and the reason).
        $this->callAfterResolving(ExceptionHandler::class, static function (ExceptionHandler $handler): void {
            if (! method_exists($handler, 'renderable')) {
                return;
            }

            $handler->renderable(static function (RtiRuleViolation $violation, Request $request) {
                $dictionary = app(RtiDictionary::class);
                $scalars = array_filter($violation->context(), 'is_scalar');

                return response()->json([
                    'type' => 'https://httpstatuses.com/'.$violation->httpStatus(),
                    'title' => $violation->errorCode(),
                    'status' => $violation->httpStatus(),
                    'detail' => $dictionary->text($request->user()->locale ?? app()->getLocale(), 'RTI.ERR.'.$violation->errorCode(), $scalars),
                    'code' => $violation->errorCode(),
                ] + ($violation->context() === [] ? [] : ['context' => $violation->context()]), $violation->httpStatus(), ['Content-Type' => 'application/problem+json']);
            });
        });
    }
}
