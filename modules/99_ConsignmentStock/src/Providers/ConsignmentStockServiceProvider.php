<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Providers;

use Illuminate\Contracts\Debug\ExceptionHandler;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\ConsignmentStock\Application\Services\ConsignmentDictionary;
use Modules\ConsignmentStock\Console\EnforceConsignmentDeadlinesCommand;
use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;
use Modules\ConsignmentStock\Domain\Fiscal\FiscalStrategyResolver;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentConsumptionDeclaration;
use Modules\ConsignmentStock\Models\ConsignmentRegisterEntry;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;
use Modules\ConsignmentStock\Policies\ConsignmentStockPolicy;

/**
 * Mod 186 — consignment stock, goods on approval and call-off stock (Issue #432): agreements with a virtual warehouse at the partner, lot positions tied to the
 * original DDT (FIFO, 365 day deadline), the register of Art. 50 co. 5-bis DL 331/1993 and the fiscal strategies of Italy / EU and Switzerland.
 */
final class ConsignmentStockServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(FiscalStrategyResolver::class, static fn (): FiscalStrategyResolver => FiscalStrategyResolver::default());
        $this->app->singleton(ConsignmentDictionary::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'consignment-stock');

        foreach ([ConsignmentAndApprovalStockAgreement::class, ConsignmentStockLotPosition::class, ConsignmentConsumptionDeclaration::class, ConsignmentRegisterEntry::class] as $model) {
            Gate::policy($model, ConsignmentStockPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([EnforceConsignmentDeadlinesCommand::class]);
        }

        // A business rule violation is an RFC 7807 problem with the detail taken from the translation store (CONSIGNMENT.ERR.<code>).
        $this->callAfterResolving(ExceptionHandler::class, static function (ExceptionHandler $handler): void {
            if (! method_exists($handler, 'renderable')) {
                return;
            }

            $handler->renderable(static function (ConsignmentRuleViolation $violation, Request $request) {
                $dictionary = app(ConsignmentDictionary::class);
                $scalars = array_filter($violation->context(), 'is_scalar');

                return response()->json([
                    'type' => 'https://httpstatuses.com/'.$violation->httpStatus(),
                    'title' => $violation->errorCode(),
                    'status' => $violation->httpStatus(),
                    'detail' => $dictionary->text($request->user()?->locale ?? app()->getLocale(), 'CONSIGNMENT.ERR.'.$violation->errorCode(), $scalars),
                    'code' => $violation->errorCode(),
                ] + ($violation->context() === [] ? [] : ['context' => $violation->context()]), $violation->httpStatus(), ['Content-Type' => 'application/problem+json']);
            });
        });
    }
}
