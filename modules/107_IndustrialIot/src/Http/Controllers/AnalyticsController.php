<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IndustrialIot\Application\Queries\AndonBoardQuery;
use Modules\IndustrialIot\Application\Queries\DowntimeQueries;
use Modules\IndustrialIot\Application\Queries\EnergyQueries;
use Modules\IndustrialIot\Http\Controllers\Concerns\InteractsWithIot;
use Modules\IndustrialIot\Http\Requests\PeriodRequest;
use Modules\IndustrialIot\Models\IoTGateway;
use OpenApi\Attributes as OA;

/**
 * Read models: the live Andon board, the downtime Pareto and the energy consumption dashboard.
 */
final class AnalyticsController extends Controller
{
    use ApiResponse;
    use InteractsWithIot;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/iot/andon-board', operationId: 'iotAndonBoard', summary: 'Live shop floor board: status, OEE, work order, counters, power and open stops per machine', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Board')])]
    public function andonBoard(AndonBoardQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', IoTGateway::class);

        return $this->successResponse($query->board(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/iot/analytics/downtime-pareto', operationId: 'iotDowntimePareto', summary: 'Pareto of the machine downtime by stop category, micro-stops against prolonged stops', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Pareto')])]
    public function downtimePareto(PeriodRequest $request, DowntimeQueries $query): JsonResponse
    {
        Gate::authorize('viewAny', IoTGateway::class);

        return $this->successResponse($query->pareto($request->from(), $request->to(), $request->filter('work_center_id'), $request->filter('shift_id')), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/iot/analytics/energy-consumption', operationId: 'iotEnergyConsumption', summary: 'Energy consumption and allocated cost per work order, load trend and ex-ante / ex-post baseline', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Energy')])]
    public function energyConsumption(PeriodRequest $request, EnergyQueries $query): JsonResponse
    {
        Gate::authorize('viewAny', IoTGateway::class);
        $from = $request->from();
        $to = $request->to();
        $order = $request->filter('work_order_id');
        $center = $request->filter('work_center_id');

        return $this->successResponse([
            'period' => ['from' => $from->toIso8601String(), 'to' => $to->toIso8601String()],
            'totals' => $query->totals($from, $to, $order, $center),
            'work_orders' => $query->perWorkOrder($from, $to, $order, $center),
            'load_trend' => $query->loadTrend($from, $to, $order, $center),
            'baseline' => $query->baseline($from, $to, $center),
        ], $this->message('loaded'));
    }
}
