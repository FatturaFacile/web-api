<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Providers;

use Illuminate\Contracts\Debug\ExceptionHandler;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\IndustrialEam\Application\Contracts\SpareStockGateway;
use Modules\IndustrialEam\Application\Contracts\WorkCenterCapacityPort;
use Modules\IndustrialEam\Application\Services\EamDictionary;
use Modules\IndustrialEam\Application\Services\InternalCapacityBlockAdapter;
use Modules\IndustrialEam\Application\Services\InventoryStockGateway;
use Modules\IndustrialEam\Console\EvaluatePreventiveMaintenanceCommand;
use Modules\IndustrialEam\Domain\Exceptions\EamRuleViolation;
use Modules\IndustrialEam\Events\CountersRecorded;
use Modules\IndustrialEam\Listeners\EvaluatePlansOnCounterReading;
use Modules\IndustrialEam\Models\EamAsset;
use Modules\IndustrialEam\Models\EamCapacityBlock;
use Modules\IndustrialEam\Models\EamChecklistTemplate;
use Modules\IndustrialEam\Models\EamCounterReading;
use Modules\IndustrialEam\Models\EamCriticalSpare;
use Modules\IndustrialEam\Models\EamFailureCode;
use Modules\IndustrialEam\Models\EamInspectionSchedule;
use Modules\IndustrialEam\Models\EamPreventivePlan;
use Modules\IndustrialEam\Models\EamRegisterEntry;
use Modules\IndustrialEam\Models\EamWorkOrder;
use Modules\IndustrialEam\Models\EamWorkOrderPart;
use Modules\IndustrialEam\Policies\EamPolicy;

/**
 * Issue #395 — industrial EAM / CMMS (Mod 149): functional asset hierarchy with running hours and strokes counters, preventive plans by calendar, hours,
 * strokes or IoT threshold, shop floor breakdown dispatch, work orders with the LOTO permit, MRO critical spare parts, MTBF / MTTR / availability and the
 * statutory safety register (SUVA / EKAS and D.Lgs. 81/08 Art. 71).
 */
final class IndustrialEamServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->mergeConfigFrom(__DIR__.'/../../config/eam.php', 'eam');
        $this->app->singleton(EamDictionary::class);
        $this->app->bind(SpareStockGateway::class, InventoryStockGateway::class);
        $this->app->bind(WorkCenterCapacityPort::class, InternalCapacityBlockAdapter::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'eam');

        foreach ([
            EamAsset::class, EamPreventivePlan::class, EamWorkOrder::class, EamWorkOrderPart::class, EamCriticalSpare::class, EamRegisterEntry::class,
            EamInspectionSchedule::class, EamCapacityBlock::class, EamCounterReading::class, EamFailureCode::class, EamChecklistTemplate::class,
        ] as $model) {
            Gate::policy($model, EamPolicy::class);
        }

        Event::listen(CountersRecorded::class, EvaluatePlansOnCounterReading::class);

        if ($this->app->runningInConsole()) {
            $this->commands([EvaluatePreventiveMaintenanceCommand::class]);
        }

        // A business rule violation is an RFC 7807 problem with the detail taken from the translation store (EAM.ERR.<code>).
        $this->callAfterResolving(ExceptionHandler::class, static function (ExceptionHandler $handler): void {
            if (! method_exists($handler, 'renderable')) {
                return;
            }

            $handler->renderable(static function (EamRuleViolation $violation, Request $request) {
                $dictionary = app(EamDictionary::class);
                $scalars = array_filter($violation->context(), 'is_scalar');

                return response()->json([
                    'type' => 'https://httpstatuses.com/'.$violation->httpStatus(),
                    'title' => $violation->errorCode(),
                    'status' => $violation->httpStatus(),
                    'detail' => $dictionary->text($dictionary->locale(), 'EAM.ERR.'.$violation->errorCode(), $scalars),
                    'code' => $violation->errorCode(),
                ] + ($violation->context() === [] ? [] : ['context' => $violation->context()]), $violation->httpStatus(), ['Content-Type' => 'application/problem+json']);
            });
        });
    }
}
