<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\StrategicFinancialPlanning\Domain\Enums\AmortizationType;
use Modules\StrategicFinancialPlanning\Domain\Enums\CovenantCode;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\RateBenchmark;
use Modules\StrategicFinancialPlanning\Domain\Services\CovenantEvaluator;
use Modules\StrategicFinancialPlanning\Domain\Services\DriverCatalog;
use Modules\StrategicFinancialPlanning\Domain\Services\MonteCarloSimulator;
use Modules\StrategicFinancialPlanning\Http\Controllers\Concerns\InteractsWithPlanning;
use Modules\StrategicFinancialPlanning\Models\FinancialPlan;
use OpenApi\Attributes as OA;

/**
 * Codes the workbench builds its controls from: the drivers (group, unit, bounds, step), the enums, the default covenants and the shocks
 * of the tornado analysis. The labels are dictionary keys (`sfp.driver.<key>`, `sfp.driver_group.<group>`, ...).
 */
final class MetaController extends Controller
{
    use ApiResponse;
    use InteractsWithPlanning;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/financial-plans/meta', operationId: 'financialPlansMeta', summary: 'Driver catalog, enums, default covenants and tornado shocks', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Meta')])]
    public function show(): JsonResponse
    {
        Gate::authorize('viewAny', FinancialPlan::class);

        return $this->successResponse([
            'drivers' => DriverCatalog::definitions(),
            'jurisdictions' => Jurisdiction::values(),
            'amortization_types' => AmortizationType::values(),
            'benchmarks' => RateBenchmark::values(),
            'covenant_codes' => CovenantCode::values(),
            'default_covenants' => CovenantEvaluator::defaultThresholds(),
            'sensitivity_shocks' => DriverCatalog::sensitivityShocks(),
            'horizon_months' => ['min' => 12, 'max' => 60, 'default' => 36],
            'monte_carlo' => ['min_iterations' => MonteCarloSimulator::MIN_ITERATIONS, 'max_iterations' => MonteCarloSimulator::MAX_ITERATIONS, 'default_iterations' => 250],
        ], $this->message('loaded'));
    }
}
