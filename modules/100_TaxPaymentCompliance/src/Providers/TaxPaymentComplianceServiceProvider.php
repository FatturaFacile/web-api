<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Providers;

use Illuminate\Contracts\Debug\ExceptionHandler;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\TaxPaymentCompliance\Application\Services\TaxPaymentDictionary;
use Modules\TaxPaymentCompliance\Application\Strategies\ChEstvCantonalTaxInstallmentsStrategy;
use Modules\TaxPaymentCompliance\Application\Strategies\ItF24CbiEntratelRavvedimentoStrategy;
use Modules\TaxPaymentCompliance\Application\Strategies\TaxPaymentStrategyResolver;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;
use Modules\TaxPaymentCompliance\Models\LegalInterestRate;
use Modules\TaxPaymentCompliance\Models\Pain001Export;
use Modules\TaxPaymentCompliance\Models\RavvedimentoOperosoCalculation;
use Modules\TaxPaymentCompliance\Models\SwissTaxInstallmentSchedule;
use Modules\TaxPaymentCompliance\Models\TaxCode;
use Modules\TaxPaymentCompliance\Models\TaxCredit;
use Modules\TaxPaymentCompliance\Models\TaxpayerProfile;
use Modules\TaxPaymentCompliance\Models\VstDeclaration;
use Modules\TaxPaymentCompliance\Models\VstRefundClaim;
use Modules\TaxPaymentCompliance\Policies\TaxPaymentPolicy;

/**
 * Mod 165 — F24 tax delegations, credit offsets, ravvedimento operoso and Swiss IFD / cantonal / ESTV / Verrechnungssteuer installments (Issue #411).
 */
final class TaxPaymentComplianceServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(TaxPaymentDictionary::class);
        $this->app->singleton(TaxPaymentStrategyResolver::class, static fn ($app): TaxPaymentStrategyResolver => new TaxPaymentStrategyResolver([
            $app->make(ItF24CbiEntratelRavvedimentoStrategy::class),
            $app->make(ChEstvCantonalTaxInstallmentsStrategy::class),
        ]));
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'tax-payments');

        foreach ([ItalianF24TaxDelegation::class, LegalInterestRate::class, Pain001Export::class, RavvedimentoOperosoCalculation::class, SwissTaxInstallmentSchedule::class, TaxCode::class, TaxCredit::class, TaxpayerProfile::class, VstDeclaration::class, VstRefundClaim::class] as $model) {
            Gate::policy($model, TaxPaymentPolicy::class);
        }

        // A business rule violation is an RFC 7807 problem with the detail taken from the translation store (TAXPAY.ERR.<code>).
        $this->callAfterResolving(ExceptionHandler::class, static function (ExceptionHandler $handler): void {
            if (! method_exists($handler, 'renderable')) {
                return;
            }

            $handler->renderable(static function (TaxPaymentRuleViolation $violation, Request $request) {
                $dictionary = app(TaxPaymentDictionary::class);
                $scalars = array_filter($violation->context(), 'is_scalar');

                return response()->json([
                    'type' => 'https://httpstatuses.com/'.$violation->httpStatus(),
                    'title' => $violation->errorCode(),
                    'status' => $violation->httpStatus(),
                    'detail' => $dictionary->text(data_get($request->user(), 'locale') ?? app()->getLocale(), 'TAXPAY.ERR.'.$violation->errorCode(), $scalars),
                    'code' => $violation->errorCode(),
                ] + ($violation->context() === [] ? [] : ['context' => $violation->context()]), $violation->httpStatus(), ['Content-Type' => 'application/problem+json']);
            });
        });
    }
}
