<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\FxHedgingTreasury\Application\Handlers\ComputeNetCurrencyExposureAndHedgeRatioHandler;
use Modules\FxHedgingTreasury\Application\Handlers\SimulateFxSensitivityHandler;
use Modules\FxHedgingTreasury\Application\Queries\ComputeNetCurrencyExposureAndHedgeRatioQuery;
use Modules\FxHedgingTreasury\Application\Queries\SimulateFxSensitivityQuery;
use Modules\FxHedgingTreasury\Http\Controllers\Concerns\InteractsWithFxHedging;
use Modules\FxHedgingTreasury\Http\Requests\ExposureRequest;
use Modules\FxHedgingTreasury\Http\Requests\SensitivityRequest;
use OpenApi\Attributes as OA;

/**
 * Net currency exposure matrix with the hedge ratio per month and the EUR/CHF, USD/CHF margin sensitivity simulation.
 */
final class FxExposureController extends Controller
{
    use ApiResponse;
    use InteractsWithFxHedging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fx-hedging/exposure', operationId: 'fxHedgingExposure', summary: 'Monthly net FX exposure against the active hedges, with the hedge ratio per bucket', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Exposure matrix')])]
    public function exposure(ExposureRequest $request, ComputeNetCurrencyExposureAndHedgeRatioHandler $handler): JsonResponse
    {
        $query = new ComputeNetCurrencyExposureAndHedgeRatioQuery(
            $this->day($request->validated('as_of')),
            (int) ($request->validated('horizon_months') ?? 12),
            array_map('strval', (array) ($request->validated('currencies') ?? [])),
        );

        return $this->successResponse($handler->handle($query), $this->message('exposure_computed'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/sensitivity', operationId: 'fxHedgingSensitivity', summary: 'Margin sensitivity to a shock on EUR/CHF, USD/CHF (simulation, nothing is saved)', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Simulation')])]
    public function sensitivity(SensitivityRequest $request, SimulateFxSensitivityHandler $handler): JsonResponse
    {
        $shocks = [];

        foreach ((array) $request->validated('shocks') as $currency => $percent) {
            $shocks[strtoupper((string) $currency)] = (string) $percent;
        }

        $query = new SimulateFxSensitivityQuery($this->day($request->validated('as_of')), $shocks, (int) ($request->validated('horizon_months') ?? 12));

        return $this->successResponse($handler->handle($query), $this->message('sensitivity_computed'));
    }
}
