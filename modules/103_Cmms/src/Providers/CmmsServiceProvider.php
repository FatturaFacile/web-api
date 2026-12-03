<?php

declare(strict_types=1);

namespace Modules\Cmms\Providers;

use App\Events\Inventory\StockMovementRecorded;
use Illuminate\Contracts\Debug\ExceptionHandler;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\Cmms\Application\Contracts\RequisitionGateway;
use Modules\Cmms\Application\Contracts\StockGateway;
use Modules\Cmms\Application\Services\CmmsDictionary;
use Modules\Cmms\Application\Services\InventoryStockGateway;
use Modules\Cmms\Application\Services\ProcurementRequisitionGateway;
use Modules\Cmms\Console\EvaluateMaintenancePlansCommand;
use Modules\Cmms\Console\EvaluateSparePartReordersCommand;
use Modules\Cmms\Domain\Exceptions\CmmsRuleViolation;
use Modules\Cmms\Events\MeterReadingRecorded;
use Modules\Cmms\Listeners\EvaluatePlansOnMeterReading;
use Modules\Cmms\Listeners\EvaluateReorderOnStockMovement;
use Modules\Cmms\Models\CmmsAsset;
use Modules\Cmms\Models\CmmsMaintenancePlan;
use Modules\Cmms\Models\CmmsMeterReading;
use Modules\Cmms\Models\CmmsReorderRequest;
use Modules\Cmms\Models\CmmsSparePart;
use Modules\Cmms\Models\CmmsWorkOrder;
use Modules\Cmms\Policies\CmmsPolicy;

/**
 * Issue #202 — CMMS: asset hierarchy with meters and telemetry, preventive / usage / hybrid maintenance plans, corrective work orders with MTBF / MTTR,
 * critical spare parts and automated reorder requests.
 */
final class CmmsServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->mergeConfigFrom(__DIR__.'/../../config/cmms.php', 'cmms');
        $this->app->singleton(CmmsDictionary::class);
        $this->app->bind(StockGateway::class, InventoryStockGateway::class);
        $this->app->bind(RequisitionGateway::class, ProcurementRequisitionGateway::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([CmmsAsset::class, CmmsMeterReading::class, CmmsMaintenancePlan::class, CmmsWorkOrder::class, CmmsSparePart::class, CmmsReorderRequest::class] as $model) {
            Gate::policy($model, CmmsPolicy::class);
        }

        Event::listen(MeterReadingRecorded::class, EvaluatePlansOnMeterReading::class);
        Event::listen(StockMovementRecorded::class, EvaluateReorderOnStockMovement::class);

        if ($this->app->runningInConsole()) {
            $this->commands([EvaluateMaintenancePlansCommand::class, EvaluateSparePartReordersCommand::class]);
        }

        // A business rule violation is an RFC 7807 problem with the detail taken from the translation store (CMMS.ERR.<code>).
        $this->callAfterResolving(ExceptionHandler::class, static function (ExceptionHandler $handler): void {
            if (! method_exists($handler, 'renderable')) {
                return;
            }

            $handler->renderable(static function (CmmsRuleViolation $violation, Request $request) {
                $dictionary = app(CmmsDictionary::class);
                $scalars = array_filter($violation->context(), 'is_scalar');

                return response()->json([
                    'type' => 'https://httpstatuses.com/'.$violation->httpStatus(),
                    'title' => $violation->errorCode(),
                    'status' => $violation->httpStatus(),
                    'detail' => $dictionary->text($request->user()->locale ?? app()->getLocale(), 'CMMS.ERR.'.$violation->errorCode(), $scalars),
                    'code' => $violation->errorCode(),
                ] + ($violation->context() === [] ? [] : ['context' => $violation->context()]), $violation->httpStatus(), ['Content-Type' => 'application/problem+json']);
            });
        });
    }
}
