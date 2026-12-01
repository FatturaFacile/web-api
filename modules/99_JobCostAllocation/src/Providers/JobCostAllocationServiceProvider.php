<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Providers;

use Illuminate\Contracts\Debug\ExceptionHandler;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\JobCostAllocation\Application\Contracts\JobCostSource;
use Modules\JobCostAllocation\Application\Services\JobCostDictionary;
use Modules\JobCostAllocation\Domain\Exceptions\JobCostAllocationRuleViolation;
use Modules\JobCostAllocation\Infrastructure\DatabaseJobCostSource;
use Modules\JobCostAllocation\Models\AllocationDriverWeight;
use Modules\JobCostAllocation\Models\CostAllocationPool;
use Modules\JobCostAllocation\Models\IndirectHourReconciliation;
use Modules\JobCostAllocation\Models\JobCostAllocationRun;
use Modules\JobCostAllocation\Models\JobFullCostSnapshot;
use Modules\JobCostAllocation\Models\JobIndirectCostPosting;
use Modules\JobCostAllocation\Policies\JobCostAllocationPolicy;

/**
 * Mod 204 — job cost allocation and three level full costing (Issue #450): overhead pools with their allocation keys, the indirect hours reconciliation, the
 * what-if simulation with the Sankey payload, the immutable monthly consolidation and reversal, the job income statement with the three margins and the
 * year-end WIP valuation for OIC 23 and Swiss GAAP FER 22.
 */
final class JobCostAllocationServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->bind(JobCostSource::class, DatabaseJobCostSource::class);
        $this->app->singleton(JobCostDictionary::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([CostAllocationPool::class, JobCostAllocationRun::class, AllocationDriverWeight::class, IndirectHourReconciliation::class, JobIndirectCostPosting::class, JobFullCostSnapshot::class] as $model) {
            Gate::policy($model, JobCostAllocationPolicy::class);
        }

        // A business rule violation is an RFC 7807 problem with the detail taken from the translation store (JOBCOST.ERR.<code>).
        $this->callAfterResolving(ExceptionHandler::class, static function (ExceptionHandler $handler): void {
            if (! method_exists($handler, 'renderable')) {
                return;
            }

            $handler->renderable(static function (JobCostAllocationRuleViolation $violation, Request $request) {
                $dictionary = app(JobCostDictionary::class);
                $scalars = array_filter($violation->context(), 'is_scalar');

                return response()->json([
                    'type' => 'https://httpstatuses.com/'.$violation->httpStatus(),
                    'title' => $violation->errorCode(),
                    'status' => $violation->httpStatus(),
                    'detail' => $dictionary->text($request->user()->locale ?? app()->getLocale(), 'JOBCOST.ERR.'.strtoupper($violation->errorCode()), $scalars),
                    'code' => $violation->errorCode(),
                ] + ($violation->context() === [] ? [] : ['context' => $violation->context()]), $violation->httpStatus(), ['Content-Type' => 'application/problem+json']);
            });
        });
    }
}
